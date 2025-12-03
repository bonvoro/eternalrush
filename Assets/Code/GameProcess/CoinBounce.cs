using UnityEngine;

namespace Code.GameProcess
{
    public class CoinBounce : MonoBehaviour
    {
        [Header("Bounce settings")]
        public float amplitude = 0.25f;
        public float frequency = 2f;

        private Vector3 _startWorldPos;

        private void Start()
        {
            _startWorldPos = transform.position;
        }

        private void Update()
        {
            Vector3 pos = _startWorldPos;
            pos.y += Mathf.Sin(Time.time * frequency) * amplitude;
            transform.position = pos;
            transform.Rotate(Vector3.up, 180f * Time.deltaTime, Space.World);
        }
    }
}