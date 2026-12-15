using R3;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RottenNoble.Cores.Input
{
    public class InputManager : MonoBehaviour, InputSchema.ITouchActions
    {
        public ReadOnlyReactiveProperty<Vector2> TouchPosition => touchPosition;
        private readonly ReactiveProperty<Vector2> touchPosition = new(Vector2.zero);

        public ReadOnlyReactiveProperty<bool> TouchPressed => touchPressed;
        private readonly ReactiveProperty<bool> touchPressed = new(false);

        public ReadOnlyReactiveProperty<Vector2> TouchBeganPosition => touchBeganPosition;
        private readonly ReactiveProperty<Vector2> touchBeganPosition = new(Vector2.zero);

        public ReadOnlyReactiveProperty<Vector2> DragDelta => dragDelta;
        private readonly ReactiveProperty<Vector2> dragDelta = new(Vector2.zero);

        private InputSchema inputSchema;
        private bool inputEnabled = true;

        private void Awake()
        {
            inputSchema = new InputSchema();
            inputSchema.Touch.AddCallbacks(this);
        }

        private void OnEnable()
        {
            inputSchema.Touch.Enable();
        }

        private void OnDisable()
        {
            inputSchema.Touch.Disable();
        }

        private void OnDestroy()
        {
            inputSchema.Dispose();
        }

        // ─── ITouchActions ────────────────────────────────────────────────────

        public void OnPress(InputAction.CallbackContext context)
        {
            if (inputEnabled == false) return;

            if (context.started)
            {
                touchBeganPosition.Value = touchPosition.Value;
                touchPressed.Value = true;
            }
            else if (context.canceled)
            {
                touchPressed.Value = false;
            }
        }

        public void OnPosition(InputAction.CallbackContext context)
        {
            if (inputEnabled == false) return;
            if (context.performed)
                touchPosition.Value = context.ReadValue<Vector2>();
        }

        public void OnDrag(InputAction.CallbackContext context)
        {
            if (inputEnabled == false) return;
            dragDelta.Value = context.performed ? context.ReadValue<Vector2>() : Vector2.zero;
        }

        // ─── Control ──────────────────────────────────────────────────────────

        public void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
            if (enabled == false)
            {
                touchPressed.Value = false;
                dragDelta.Value = Vector2.zero;
            }
        }
    }
}
