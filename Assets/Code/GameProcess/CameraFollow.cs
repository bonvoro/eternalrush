using UnityEngine;

namespace Code.GameProcess
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform player;
        public Vector3 offset = new Vector3(0, 5, -4);
        public float smoothSpeed = 0.125f;
        private bool _isplayerNull;

        private void Awake()
        {
            _isplayerNull = player == null;
        }

        private void Start()
        {
            if (player == null) return;
            transform.position = player.position + offset;
            transform.rotation = Quaternion.Euler(10f, 0f, 0f);
        }

        private void LateUpdate()
        {
            if (_isplayerNull) return;

            var desiredPosition = player.position + offset;
            var smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;

            transform.rotation = Quaternion.Euler(10f, 0f, 0f);
        }
    }
}