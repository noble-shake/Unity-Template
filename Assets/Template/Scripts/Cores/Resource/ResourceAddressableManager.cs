using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace RottenNoble.Cores.Resource
{
    public class ResourceAddressableManager : IResourceManager
    {
        private readonly Dictionary<string, UnityEngine.Object> assetCache = new();
        private readonly Dictionary<string, AsyncOperationHandle> assetHandles = new();
        // 라벨 로드는 부를 때마다 handle이 새로 생긴다. 주소와 같은 이름의 라벨이 있어도 섞이지 않게 따로 모은다.
        private readonly List<AsyncOperationHandle> labelHandles = new();
        private readonly Dictionary<EntityId, (UnityEngine.Object instance, Action<UnityEngine.Object> release)> instancesById = new();

        public async UniTask<T> LoadAsync<T>(string path, Action<string, float> onProgress = null) where T : UnityEngine.Object
        {
            if (assetCache.TryGetValue(path, out var cached))
                return cached as T;

            var handle = Addressables.LoadAssetAsync<T>(path);
            while (handle.IsDone == false)
            {
                onProgress?.Invoke(path, handle.PercentComplete);
                await UniTask.Yield();
            }

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                Addressables.Release(handle);
                throw new Exception($"Addressables Load failed: {path}");
            }

            // 기다리는 동안 같은 path의 다른 호출이 먼저 끝났으면 이 handle은 남는 것이므로 놓는다.
            if (assetCache.TryGetValue(path, out var loadedMeanwhile))
            {
                Addressables.Release(handle);
                return loadedMeanwhile as T;
            }

            assetCache[path] = handle.Result;
            assetHandles[path] = handle;
            return handle.Result;
        }

        public async UniTask<List<T>> LoadsAsync<T>(List<string> paths, Action<string, float> onProgress = null) where T : UnityEngine.Object
        {
            var results = new List<T>(paths.Count);
            foreach (var path in paths)
                results.Add(await LoadAsync<T>(path, onProgress));
            return results;
        }

        public async UniTask<List<T>> LoadByLabelAsync<T>(string label, Action<string, float> onProgress = null) where T : UnityEngine.Object
        {
            var handle = Addressables.LoadAssetsAsync<T>((object)label, null);
            labelHandles.Add(handle);

            while (handle.IsDone == false)
            {
                onProgress?.Invoke(label, handle.PercentComplete);
                await UniTask.Yield();
            }

            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                labelHandles.Remove(handle);
                Addressables.Release(handle);
                throw new Exception($"Addressables Label Load failed: {label}");
            }

            return new List<T>(handle.Result);
        }

        public async UniTask<T> CreateInstanceAsync<T>(string path, Transform parent) where T : UnityEngine.Object
        {
            if (typeof(T) == typeof(GameObject))
            {
                var h = Addressables.InstantiateAsync(path, parent);
                while (h.IsDone == false)
                    await UniTask.Yield();

                if (h.Status != AsyncOperationStatus.Succeeded)
                    throw new Exception($"Addressables Instantiate failed: {path}");

                var go = h.Result;
                go.name = StripCloneSuffix(go.name);
                RegisterInstance(go, obj => Addressables.ReleaseInstance((GameObject)obj));
                return go as T;
            }

            var asset = await LoadAsync<T>(path);
            var inst = UnityEngine.Object.Instantiate(asset, parent);
            inst.name = StripCloneSuffix(inst.name);
            RegisterInstance(inst, obj => UnityEngine.Object.Destroy(obj));
            return inst;
        }

        public async UniTask<List<T>> CreateInstancesAsync<T>(List<string> paths, Transform parent) where T : UnityEngine.Object
        {
            var results = new List<T>(paths.Count);
            foreach (var path in paths)
                results.Add(await CreateInstanceAsync<T>(path, parent));
            return results;
        }

        public void DeleteInstance(UnityEngine.Object instanceObject)
        {
            if (instanceObject == null)
                return;

            EntityId id = instanceObject.GetEntityId();
            if (instancesById.TryGetValue(id, out var entry) == false)
                return;

            entry.release?.Invoke(entry.instance);
            instancesById.Remove(id);
        }

        public void Dispose()
        {
            foreach (var entry in instancesById.Values)
                entry.release?.Invoke(entry.instance);
            instancesById.Clear();

            foreach (var handle in assetHandles.Values)
            {
                if (handle.IsValid())
                    Addressables.Release(handle);
            }

            assetHandles.Clear();

            foreach (var handle in labelHandles)
            {
                if (handle.IsValid())
                    Addressables.Release(handle);
            }

            labelHandles.Clear();
            assetCache.Clear();
        }

        private void RegisterInstance(UnityEngine.Object obj, Action<UnityEngine.Object> release)
        {
            EntityId id = obj.GetEntityId();
            if (instancesById.ContainsKey(id) == false)
                instancesById[id] = (obj, release);
        }

        private static string StripCloneSuffix(string instanceName)
            => instanceName.Replace("(Clone)", "").Trim();
    }
}
