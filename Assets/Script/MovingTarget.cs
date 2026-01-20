using UnityEngine;

namespace Script
{
    public class MovingTarget : MonoBehaviour
    {
        public float speed = 3f;
        public float range = 5f;

        private Vector3 _startPos;

        private void Start()
        {
            _startPos = transform.position;
        }

        private void Update()
        {
            float offset = Mathf.Sin(Time.time * speed) * range;
            transform.position = _startPos + Vector3.right * offset;
        }
    }
}