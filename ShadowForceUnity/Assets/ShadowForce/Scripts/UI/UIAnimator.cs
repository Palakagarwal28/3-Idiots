using System;
using System.Collections;
using UnityEngine;

namespace ShadowForce.UI
{
    /// <summary>
    /// Native coroutine animation helpers using unscaled time so menus animate smoothly even while paused.
    /// Zero external dependencies (works without DOTween).
    /// </summary>
    public static class UIAnimator
    {
        public static IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration, bool interactableAtEnd, Action onComplete = null)
        {
            if (cg == null) yield break;
            cg.alpha = from;
            cg.gameObject.SetActive(true);
            float t = 0f;
            duration = Mathf.Max(0.01f, duration);
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                cg.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration));
                yield return null;
            }
            cg.alpha = to;
            cg.interactable = interactableAtEnd;
            cg.blocksRaycasts = interactableAtEnd;
            if (!interactableAtEnd && Mathf.Approximately(to, 0f))
                cg.gameObject.SetActive(false);
            onComplete?.Invoke();
        }

        public static IEnumerator ScalePop(RectTransform target, float fromScale, float toScale, float duration)
        {
            if (target == null) yield break;
            float t = 0f;
            duration = Mathf.Max(0.01f, duration);
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(t / duration);
                // Subtle overshoot ease-out
                float s = Mathf.LerpUnclamped(fromScale, toScale, 1f - Mathf.Pow(1f - u, 3f));
                target.localScale = Vector3.one * s;
                yield return null;
            }
            target.localScale = Vector3.one * toScale;
        }

        public static IEnumerator SlideIn(RectTransform target, Vector2 offset, float duration, float delay = 0f)
        {
            if (target == null) yield break;
            Vector2 end = target.anchoredPosition;
            Vector2 start = end + offset;
            target.anchoredPosition = start;
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            float t = 0f;
            duration = Mathf.Max(0.01f, duration);
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration));
                target.anchoredPosition = Vector2.Lerp(start, end, u);
                yield return null;
            }
            target.anchoredPosition = end;
        }
    }
}
