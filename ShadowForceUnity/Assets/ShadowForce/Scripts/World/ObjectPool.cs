using System.Collections.Generic;
using UnityEngine;

namespace ShadowForce.World
{
    /// <summary>
    /// Simple reusable GameObject pool for rain splashes, sparks, and UI/world FX.
    /// Reduces garbage collection spikes on mid-range Android devices.
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 16;

        private readonly Queue<GameObject> _available = new Queue<GameObject>();

        private void Awake()
        {
            if (prefab == null) return;
            for (int i = 0; i < initialSize; i++) CreateItem();
        }

        private GameObject CreateItem()
        {
            var go = Instantiate(prefab, transform);
            go.SetActive(false);
            _available.Enqueue(go);
            return go;
        }

        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return null;
            var go = _available.Count > 0 ? _available.Dequeue() : CreateItem();
            go.transform.SetPositionAndRotation(position, rotation);
            go.SetActive(true);
            return go;
        }

        public void Release(GameObject go)
        {
            if (go == null) return;
            go.SetActive(false);
            _available.Enqueue(go);
        }
    }
}
