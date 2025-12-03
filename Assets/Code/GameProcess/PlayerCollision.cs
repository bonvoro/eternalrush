using UnityEngine;

namespace Code
{
    public class PlayerCollision : MonoBehaviour
    {
        private bool _hasDied;

        private void OnCollisionEnter(Collision collision)
        {
            if (_hasDied) return;
            if (!collision.gameObject.CompareTag("Obstacle")) return;

            ContactPoint contact = collision.contacts[0];

            // Якщо гравець приземлився зверху — не помирає
            if (contact.normal.y > 0.5f)
            {
                return;
            }

            // Інакше — помирає
            _hasDied = true;

            GameProcessUI gameUI = FindFirstObjectByType<GameProcessUI>();
            if (gameUI != null)
            {
                gameUI.ShowGameOver();
            }

            PlayerMovement movement = GetComponent<PlayerMovement>();
            if (movement != null)
            {
                movement.enabled = false;
            }
        }
    }
}