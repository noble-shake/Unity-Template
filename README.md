# Unity-Template

새 Unity 프로젝트의 **부트스트랩 원본**. 게임이 아니다.
[`DevelopPrompt`](https://github.com/noble-shake/DevelopPrompt)의 `Unity/01_PROJECT_SETUP.md`가
규정한 상태를 실제로 열리는 프로젝트 형태로 굳혀 둔 것이다.

## 쓰는 법

1. GitHub에서 **Use this template** → 새 저장소를 만든다 (clone/fork가 아니다 — 히스토리를 물려받지 않는다).
2. Unity Hub에서 그 폴더를 연다. 패키지가 복원될 때까지 기다린다.
3. `Assets/Template/`을 제품명으로 바꾼다.
4. `ProjectSettings` → Player에서 `companyName`·`productName`·`applicationIdentifier`를 채운다.
5. `CLAUDE.md`의 `{}` 자리를 실제 경로·등록명으로 채운다.
6. DevelopPrompt에 `TOOLS/new_project.cmd`로 `CurrentProject/_{프로젝트명}/`을 만든다.

## 들어 있는 것

| 항목 | 내용 |
|---|---|
| Unity | **6000.4.0b11** — `ProjectSettings/ProjectVersion.txt`가 유일한 진실 |
| 렌더 | URP 17.4.0. PC·Mobile 2티어 (`PC_RPAsset`/`PC_Renderer`, `Mobile_RPAsset`/`Mobile_Renderer`) |
| DI | VContainer 1.17.0 |
| 비동기 | UniTask |
| 리액티브 | R3 1.3.0 (+ NuGet R3 1.3.1) |
| 이벤트 버스 | MessagePipe (+ VContainer 연동) |
| 에셋 로딩 | Addressables 2.9.1 |
| 입력 | Input System 1.19.0 (`Assets/Template/Settings/InputSchema`) |
| 직렬화 | Newtonsoft.Json 3.2.2 |
| NuGet | NuGetForUnity (`Assets/packages.config`) |

Addressables 그룹은 `Local.ScriptableObjects` · `Local.UI` · `Remote.UI`(빈 예시) 셋으로 시작한다.
`Remote.LoadPath`는 `<undefined>`다 — Offline이 기본이라 CDN 주소가 없다.

폴더 구조는 `01_PROJECT_SETUP.md` §3을 그대로 따른다.

```
Assets/
├── ArtWorkspace/
├── Template/                  # ← {Product} 자리. 새 프로젝트에서 이름을 바꾼다
│   ├── AddressableResources/
│   ├── Scenes/Develop/
│   ├── Settings/              #   URP Asset · Renderer · Volume · Build Profiles
│   └── Scripts/               #   Commons · Constants · Contents · Cores · DI
│                              #   Editor · Managers · ScriptableObjects · Utils
├── Plugins/
└── StreamingAssets/aa/          # Addressables Local 번들 출력
```

`AddressableResources/`와 `Resources/`를 나누는 기준은 **Addressables로 로드하는가**다.
`Resources/`는 통째로 빌드에 들어가므로, 번들에도 있는 에셋을 여기 두면 두 번 실린다.

## 들어 있지 않은 것 — 의도적이다

| 빠진 것 | 이유 |
|---|---|
| DOTween (Pro) | 유료 에셋. public 저장소에 커밋하지 않는다. 임포트 후 `UNITASK_DOTWEEN_SUPPORT` 정의 |
| Unity Localization · Cinemachine · Animation Rigging | `01_PROJECT_SETUP.md` §2의 코어 스택이지만 이 템플릿의 출처 프로젝트에 없었다. 버전을 지어내지 않고 비워 둔다 |
| Protobuf | 소켓을 쓰는 프로젝트에서만 추가한다 |
| Entities(ECS) · Purchasing · Cloud Build | 도메인 선택. 쓰는 프로젝트에서 추가하고 그 프로젝트의 04 문서에 기록한다 |
| 씬 | `Bootstrapper.unity` 하나뿐이다. `ScenePathSO.Main`이 비어 있어 부트 후 전환할 씬이 없다 — 첫 씬을 만들고 채운다 |

## 버전 정책

`main`이 현재 권장 버전이다. 다른 Unity 버전을 함께 유지해야 하면 폴더가 아니라
**브랜치**(`unity/6000.3` 등)로 나눈다. 같은 골격을 폴더로 복제하면 `.meta` GUID가 중복되고
유지보수가 갈래 수만큼 늘어난다.

**이 브랜치(`unity/6000.7`)는 Unity 6.7 LTS(6000.7.0f1, 2026-12-09 출시)용이다.** `main`은 6.4(6000.4.0b11)이고 6.4는 LTS가 아니다.
새 프로젝트를 LTS로 시작하려면 이 브랜치에서 만든다. Unity **7.0 LTS**가 나오면 같은 방식으로 브랜치를 더한다.

> **6.7 에디터에서 컴파일까지 확인했다 (2026-12-16).** `Bootstrapper.unity` 재생은 아직 확인하지 않았다. 재생이 확인되면 이 안내를 지운다.

| 6.7로 옮기며 바꾼 것 | 내용 |
|---|---|
| 코어 패키지 | 6.7 내장 버전으로 올렸다: URP 17.7.0, uGUI 2.7.0, Input System 6.7.0, Test Framework 1.9.0, Timeline 6.7.0, VS IDE 2.0.29. 6.7에 없는 `com.unity.modules.vr`은 뺐다 |
| Addressables | 2.9.1 → 4.2.0. 6.7 에디터가 요구하는 최소 버전이다(문서의 5.0이 아니다). `Cores/Resource`의 호출은 그대로 컴파일된다 |
| 깃 주소 패키지 | VContainer 1.17.0 → 1.19.0, R3 1.3.0 → 1.3.1. 앞 버전은 6.7에서 오류로 바뀐 API(`GetInstanceID`, 제네릭 없는 `TreeView`)를 써서 컴파일되지 않는다 |
| 템플릿 코드 | 리소스 관리자 두 개의 인스턴스 키를 `GetInstanceID()`에서 `GetEntityId()`로 바꿨다(6.4에도 있는 API) |
| 설정 | URP 에셋·그래픽·패키지 관리자 설정은 에디터가 올린 대로 커밋했다. `EditorBuildSettings`에 Addressables 설정을 등록했다 |
| 확인 | 컴파일 오류 0, EditMode 테스트 1/1, Addressables 콘텐츠 빌드 성공. 새 클론은 열기 전에 NuGet 복원이 필요하다(`Assets/Packages`가 저장소에 없다) |
