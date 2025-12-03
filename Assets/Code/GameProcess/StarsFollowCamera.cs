using UnityEngine;

namespace Code
{
    public class StarsFollowCamera : MonoBehaviour
    {
        public Transform targetCamera;

        private void LateUpdate()
        {
            if (targetCamera != null)
            {
                transform.position = targetCamera.position;
            }
        }
    }
}
