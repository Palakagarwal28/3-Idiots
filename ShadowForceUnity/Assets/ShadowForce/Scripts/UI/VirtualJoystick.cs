using UnityEngine;
using UnityEngine.EventSystems;
using ShadowForce.Core;

namespace ShadowForce.UI
{
    /// <summary>
    /// Responsive touch joystick for Android mobile play.
    /// Feeds normalized movement directly into InputManager.SetTouchMove().
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float handleRange = 48f;

        private Vector2 _input;

        private void Awake()
        {
            if (background == null) background = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null) return;
            Vector2 localPoint;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(background, eventData.position, eventData.pressEventCamera, out localPoint))
                return;

            float radius = Mathf.Max(1f, background.sizeDelta.x * 0.5f);
            _input = Vector2.ClampMagnitude(localPoint / radius, 1f);
            if (handle != null) handle.anchoredPosition = _input * handleRange;
            InputManager.Instance?.SetTouchMove(new Vector2(_input.x, 0f));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _input = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            InputManager.Instance?.SetTouchMove(Vector2.zero);
        }
    }
}
