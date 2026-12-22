using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ShadowForce.Core
{
    /// <summary>
    /// Unified keyboard + mobile touch input hub.
    /// Works out of the box with the New Input System OR legacy Input Manager.
    /// Touch UI controls (VirtualJoystick & action buttons) feed into this class.
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        [Header("Mobile UI Visibility")]
        [SerializeField] private bool forceTouchControlsInEditor = false;

        public Vector2 MoveInput { get; private set; }
        public bool IsRunHeld { get; private set; }
        public bool IsBlockHeld { get; private set; }

        public event Action OnJumpPressed;
        public event Action OnPunchPressed;
        public event Action OnKickPressed;
        public event Action OnInteractPressed;
        public event Action OnPausePressed;
        public event Action OnDodgePressed;

        private Vector2 _touchMove;
        private bool _touchRun;
        private bool _touchBlock;

        public bool UseTouchControls =>
            Application.isMobilePlatform || forceTouchControlsInEditor;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            Vector2 kbMove = ReadKeyboardMove();
            MoveInput = kbMove.sqrMagnitude > 0.01f ? Vector2.ClampMagnitude(kbMove, 1f) : _touchMove;

            bool kbRun = ReadRunHeld();
            bool kbBlock = ReadBlockHeld();
            IsRunHeld = kbRun || _touchRun;
            IsBlockHeld = kbBlock || _touchBlock;

            if (ReadJumpDown()) OnJumpPressed?.Invoke();
            if (ReadPunchDown()) OnPunchPressed?.Invoke();
            if (ReadKickDown()) OnKickPressed?.Invoke();
            if (ReadInteractDown()) OnInteractPressed?.Invoke();
            if (ReadPauseDown()) OnPausePressed?.Invoke();
            if (ReadDodgeDown()) OnDodgePressed?.Invoke();
        }

        // --- Public Touch Hooks (wired from UI buttons & VirtualJoystick) ---
        public void SetTouchMove(Vector2 input) => _touchMove = Vector2.ClampMagnitude(input, 1f);
        public void SetTouchRun(bool held) => _touchRun = held;
        public void SetTouchBlock(bool held) => _touchBlock = held;
        public void TriggerJump() => OnJumpPressed?.Invoke();
        public void TriggerPunch() => OnPunchPressed?.Invoke();
        public void TriggerKick() => OnKickPressed?.Invoke();
        public void TriggerInteract() => OnInteractPressed?.Invoke();
        public void TriggerPause() => OnPausePressed?.Invoke();
        public void TriggerDodge() => OnDodgePressed?.Invoke();

#if ENABLE_INPUT_SYSTEM
        private Vector2 ReadKeyboardMove()
        {
            var kb = Keyboard.current;
            if (kb == null) return Vector2.zero;
            float x = 0f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            return new Vector2(x, 0f);
        }
        private bool ReadRunHeld() => Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        private bool ReadBlockHeld() => Keyboard.current != null && Keyboard.current.lKey.isPressed;
        private bool ReadJumpDown() => Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        private bool ReadPunchDown() => Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame;
        private bool ReadKickDown() => Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame;
        private bool ReadInteractDown() => Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        private bool ReadPauseDown() => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        private bool ReadDodgeDown() => Keyboard.current != null && kbPressed(Keyboard.current.sKey);
        private static bool kbPressed(UnityEngine.InputSystem.Controls.KeyControl key) => key != null && key.wasPressedThisFrame;
#else
        private Vector2 ReadKeyboardMove() => new Vector2(Input.GetAxisRaw("Horizontal"), 0f);
        private bool ReadRunHeld() => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        private bool ReadBlockHeld() => Input.GetKey(KeyCode.L);
        private bool ReadJumpDown() => Input.GetKeyDown(KeyCode.Space);
        private bool ReadPunchDown() => Input.GetKeyDown(KeyCode.J);
        private bool ReadKickDown() => Input.GetKeyDown(KeyCode.K);
        private bool ReadInteractDown() => Input.GetKeyDown(KeyCode.E);
        private bool ReadPauseDown() => Input.GetKeyDown(KeyCode.Escape);
        private bool ReadDodgeDown() => Input.GetKeyDown(KeyCode.S);
#endif
    }
}
