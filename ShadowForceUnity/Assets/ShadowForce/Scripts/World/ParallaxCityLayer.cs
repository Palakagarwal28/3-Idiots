using UnityEngine;

namespace ShadowForce.World
{
    /// <summary>
    /// Smooth parallax layer for the dark nighttime city skyline, clouds, and streetlights.
    /// Supports both camera-linked gameplay parallax and subtle idle drift on the main menu.
    /// </summary>
    public class ParallaxCityLayer : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] [Range(0f, 1f)] private float parallaxFactor = 0.25f;
        [SerializeField] private float idleDriftSpeed = 0f;
        [SerializeField] private float wrapWidth = 24f;

        private Vector3 _lastCamPos;
        private float _startX;

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
            if (cameraTransform != null) _lastCamPos = cameraTransform.position;
            _startX = transform.position.x;
        }

        private void LateUpdate()
        {
            float deltaX = 0f;
            if (cameraTransform != null)
            {
                deltaX = (cameraTransform.position.x - _lastCamPos.x) * parallaxFactor;
                _lastCamPos = cameraTransform.position;
            }
            transform.position += Vector3.right * (deltaX + idleDriftSpeed * Time.unscaledDeltaTime);

            if (wrapWidth > 0f && Mathf.Abs(transform.position.x - _startX) >= wrapWidth)
            {
                float dir = Mathf.Sign(transform.position.x - _startX);
                transform.position -= Vector3.right * (wrapWidth * dir);
            }
        }
    }
}
