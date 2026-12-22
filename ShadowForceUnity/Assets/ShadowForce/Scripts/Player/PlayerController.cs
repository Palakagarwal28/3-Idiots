using UnityEngine;
using ShadowForce.Core;

namespace ShadowForce.Player
{
    /// <summary>
    /// Responsive 2D side-scrolling movement controller for the silhouette police officer.
    /// Includes coyote time, jump buffering, walk/run speeds, and clean facing flip.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 4.6f;
        [SerializeField] private float runSpeed = 7.4f;
        [SerializeField] private float acceleration = 48f;
        [SerializeField] private float deceleration = 54f;

        [Header("Jumping")]
        [SerializeField] private float jumpForce = 12.2f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.12f;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.22f;
        [SerializeField] private LayerMask groundLayer;

        [Header("Visuals")]
        [SerializeField] private Transform visualRoot;

        public bool IsGrounded { get; private set; }
        public bool IsRunning { get; private set; }
        public float HorizontalSpeed => Mathf.Abs(_rb != null ? _rb.velocity.x : 0f);
        public int FacingDirection { get; private set; } = 1;

        private Rigidbody2D _rb;
        private PlayerCombatController _combat;
        private float _coyoteTimer;
        private float _jumpBufferTimer;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _combat = GetComponent<PlayerCombatController>();
            if (visualRoot == null) visualRoot = transform;
        }

        private void OnEnable()
        {
            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnJumpPressed += HandleJumpPressed;
                InputManager.Instance.OnPausePressed += HandlePausePressed;
            }
        }

        private void OnDisable()
        {
            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnJumpPressed -= HandleJumpPressed;
                InputManager.Instance.OnPausePressed -= HandlePausePressed;
            }
        }

        private void Update()
        {
            UpdateGroundCheck();
            _coyoteTimer = IsGrounded ? coyoteTime : Mathf.Max(0f, _coyoteTimer - Time.deltaTime);
            _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - Time.deltaTime);

            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f && !IsActionLocked())
            {
                _rb.velocity = new Vector2(_rb.velocity.x, jumpForce);
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
            }
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                _rb.velocity = new Vector2(0f, _rb.velocity.y);
                return;
            }

            float moveX = InputManager.Instance != null ? InputManager.Instance.MoveInput.x : 0f;
            bool runHeld = InputManager.Instance != null && InputManager.Instance.IsRunHeld;

            if (IsActionLocked()) moveX *= 0.25f;

            IsRunning = runHeld && Mathf.Abs(moveX) > 0.1f;
            float targetVx = moveX * (IsRunning ? runSpeed : walkSpeed);
            float accel = Mathf.Abs(targetVx) > 0.01f ? acceleration : deceleration;
            float newVx = Mathf.MoveTowards(_rb.velocity.x, targetVx, accel * Time.fixedDeltaTime);
            _rb.velocity = new Vector2(newVx, _rb.velocity.y);

            if (Mathf.Abs(moveX) > 0.1f)
            {
                FacingDirection = moveX > 0f ? 1 : -1;
                Vector3 s = visualRoot.localScale;
                s.x = Mathf.Abs(s.x) * FacingDirection;
                visualRoot.localScale = s;
            }
        }

        private void UpdateGroundCheck()
        {
            if (groundCheck == null)
            {
                IsGrounded = true;
                return;
            }
            IsGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;
        }

        private bool IsActionLocked() => _combat != null && _combat.IsBlocking;
        private void HandleJumpPressed() => _jumpBufferTimer = jumpBufferTime;
        private void HandlePausePressed() => GameManager.Instance?.TogglePause();

        private void OnDrawGizmosSelected()
        {
            if (groundCheck == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
