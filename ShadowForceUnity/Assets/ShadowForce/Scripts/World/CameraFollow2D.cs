using UnityEngine;

namespace ShadowForce.World
{
    /// <summary>
    /// Smoothly follows the silhouette officer with look-ahead and horizontal level bounds.
    /// </summary>
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(1.8f, 1.4f, -10f);
        [SerializeField] private float smoothTime = 0.18f;
        [SerializeField] private float minX = -6f;
        [SerializeField] private float maxX = 36f;

        private Vector3 _velocity;

        private void LateUpdate()
        {
            if (target == null) return;
            float desiredX = Mathf.Clamp(target.position.x + offset.x, minX, maxX);
            Vector3 desired = new Vector3(desiredX, target.position.y + offset.y, offset.z);
            transform.position = Vector3.SmoothDamp(transform.position, desired, ref _velocity, smoothTime);
        }
    }
}
