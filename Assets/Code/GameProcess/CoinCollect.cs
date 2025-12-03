using Code.MainMenu;
using UnityEngine;

namespace Code.GameProcess
{
    public class CoinCollect : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            
            GameSessionManager.Instance.AddCoin();

            GameUIManager ui = FindFirstObjectByType<GameUIManager>();
            if (ui != null)
                ui.UpdateSessionCoins();

            Destroy(gameObject);
        }
    }
}