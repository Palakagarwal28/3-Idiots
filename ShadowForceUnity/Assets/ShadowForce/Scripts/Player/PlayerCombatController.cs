using System;
using UnityEngine;
using ShadowForce.Core;

namespace ShadowForce.Player
{
    /// <summary>
    /// Handles silhouette combat/intervention actions (Punch, Kick, Block, Dodge, Interact)
    /// with clean cooldowns and events for animation/SFX hookup.
    /// </summary>
    public class PlayerCombatController : MonoBehaviour
    {
        [Header("Cooldowns (seconds)")]
        [SerializeField] private float punchCooldown = 0.28f;
        [SerializeField] private float kickCooldown = 0.42f;
        [SerializeField] private float dodgeCooldown = 0.6f;

        public bool IsBlocking { get; private set; }
        public event Action OnPunch;
        public event Action OnKick;
        public event Action OnDodge;
        public event Action OnInteract;

        private float _nextActionTime;

        private void OnEnable()
        {
            if (InputManager.Instance == null) return;
            InputManager.Instance.OnPunchPressed += HandlePunch;
            InputManager.Instance.OnKickPressed += HandleKick;
            InputManager.Instance.OnDodgePressed += HandleDodge;
            InputManager.Instance.OnInteractPressed += HandleInteract;
        }

        private void OnDisable()
        {
            if (InputManager.Instance == null) return;
            InputManager.Instance.OnPunchPressed -= HandlePunch;
            InputManager.Instance.OnKickPressed -= HandleKick;
            InputManager.Instance.OnDodgePressed -= HandleDodge;
            InputManager.Instance.OnInteractPressed -= HandleInteract;
        }

        private void Update()
        {
            IsBlocking = InputManager.Instance != null && InputManager.Instance.IsBlockHeld;
        }

        private bool CanAct() =>
            Time.time >= _nextActionTime &&
            (GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing);

        private void HandlePunch()
        {
            if (!CanAct()) return;
            _nextActionTime = Time.time + punchCooldown;
            OnPunch?.Invoke();
        }

        private void HandleKick()
        {
            if (!CanAct()) return;
            _nextActionTime = Time.time + kickCooldown;
            OnKick?.Invoke();
        }

        private void HandleDodge()
        {
            if (!CanAct()) return;
            _nextActionTime = Time.time + dodgeCooldown;
            OnDodge?.Invoke();
        }

        private void HandleInteract()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;
            OnInteract?.Invoke();
        }
    }
}
