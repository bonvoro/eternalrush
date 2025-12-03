using Code.MainMenu;
using UnityEngine;
using TMPro;

namespace Code
{
    public class GameUIManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text sessionCoinsText;
        [SerializeField] private TMP_Text sessionScoreText;

        private void Start()
        {
            UpdateAllUI();
        }

        private void Update()
        {
            UpdateAllUI();
        }

        public void UpdateSessionCoins()
        {
            if (sessionCoinsText != null)
                sessionCoinsText.text = GameSessionManager.Instance.sessionCoins.ToString();
        }

        public void UpdateSessionScore()
        {
            if (sessionScoreText != null)
                sessionScoreText.text = GameSessionManager.Instance.sessionScore.ToString();
        }
        

        public void UpdateAllUI()
        {
            UpdateSessionCoins();
            UpdateSessionScore();
        }
    }
}