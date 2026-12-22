using UnityEngine;

namespace ShadowForce.Player
{
    /// <summary>
    /// Bridges PlayerController & PlayerCombatController to Unity's Animator state machine.
    /// Null-safe so Phase 1 runs smoothly even before full animation clips are created.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class PlayerAnimationController : MonoBehaviour
    {
        [SerializeField] private Animator animator;

        private static readonly int HashSpeed = Animator.StringToHash("Speed");
        private static readonly int HashRunning = Animator.StringToHash("IsRunning");
        private static readonly int HashGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int HashVerticalVel = Animator.StringToHash("VerticalVelocity");
        private static readonly int HashBlock = Animator.StringToHash("IsBlocking");
        private static readonly int HashPunch = Animator.StringToHash("Punch");
        private static readonly int HashKick = Animator.StringToHash("Kick");
        private static readonly int HashDodge = Animator.StringToHash("Dodge");
        private static readonly int HashInteract = Animator.StringToHash("Interact");

        private PlayerController _controller;
        private PlayerCombatController _combat;
        private Rigidbody2D _rb;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _combat = GetComponent<PlayerCombatController>();
            _rb = GetComponent<Rigidbody2D>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        private void OnEnable()
        {
            if (_combat == null) return;
            _combat.OnPunch += TriggerPunch;
            _combat.OnKick += TriggerKick;
            _combat.OnDodge += TriggerDodge;
            _combat.OnInteract += TriggerInteract;
        }

        private void OnDisable()
        {
            if (_combat == null) return;
            _combat.OnPunch -= TriggerPunch;
            _combat.OnKick -= TriggerKick;
            _combat.OnDodge -= TriggerDodge;
            _combat.OnInteract -= TriggerInteract;
        }

        private void Update()
        {
            if (animator == null) return;
            animator.SetFloat(HashSpeed, _controller.HorizontalSpeed);
            animator.SetBool(HashRunning, _controller.IsRunning);
            animator.SetBool(HashGrounded, _controller.IsGrounded);
            animator.SetFloat(HashVerticalVel, _rb != null ? _rb.velocity.y : 0f);
            animator.SetBool(HashBlock, _combat != null && _combat.IsBlocking);
        }

        private void TriggerPunch() { if (animator != null) animator.SetTrigger(HashPunch); }
        private void TriggerKick() { if (animator != null) animator.SetTrigger(HashKick); }
        private void TriggerDodge() { if (animator != null) animator.SetTrigger(HashDodge); }
        private void TriggerInteract() { if (animator != null) animator.SetTrigger(HashInteract); }
    }
}
