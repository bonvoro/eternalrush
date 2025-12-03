using Code.MainMenu;
using UnityEngine;

namespace Code
{
    public class DistanceTracker : MonoBehaviour
    {
        private Vector3 _startPosition;
        private bool _isTracking = true;

        private void Start()
        {
            _startPosition = transform.position;
            GameSessionManager.Instance.ResetSessionData();
        }

        private void Update()
        {
            if (!_isTracking) return;

            float distance = Vector3.Distance(_startPosition, transform.position);
            GameSessionManager.Instance.UpdateDistance(distance);
        }

        public void StopTracking()
        {
            _isTracking = false;
        }
    }
}