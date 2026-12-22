using UnityEngine;

namespace ShadowForce.World
{
    /// <summary>
    /// Subtle atmospheric emergency siren pulse alternating neon blue (#00B7FF) and red (#FF334F).
    /// Works on a SpriteRenderer glow overlay or UI Graphic without needing URP lights.
    /// </summary>
    public class SirenLightPulse : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private Color neonBlue = new Color(0f, 0.718f, 1f, 0.35f);
        [SerializeField] private Color emergencyRed = new Color(1f, 0.2f, 0.31f, 0.35f);
        [SerializeField] private float cycleSpeed = 2.4f;
        [SerializeField] private float intensityPulse = 0.6f;

        private void Awake()
        {
            if (targetRenderer == null) targetRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (targetRenderer == null) return;
            float wave = Mathf.Sin(Time.unscaledTime * cycleSpeed) * 0.5f + 0.5f;
            Color c = Color.Lerp(neonBlue, emergencyRed, wave);
            float alphaWave = 0.55f + Mathf.Abs(Mathf.Sin(Time.unscaledTime * cycleSpeed * 2f)) * intensityPulse;
            c.a = Mathf.Clamp01(c.a * alphaWave);
            targetRenderer.color = c;
        }
    }
}
