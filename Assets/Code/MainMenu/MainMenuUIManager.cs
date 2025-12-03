using TMPro;
using UnityEngine;

namespace Code.MainMenu
{
    public class MainMenuUIManager : MonoBehaviour
    {
        public static MainMenuUIManager Instance;

        [SerializeField] private TMP_Text totalCoinsText;
        [SerializeField] private TMP_Text bestScoreText;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else Destroy(gameObject);
        }

        private void OnEnable()
        {
            Invoke(nameof(UpdateUI), 0.05f);
        }

        public void UpdateUI()
        {
            if (GameSessionManager.Instance == null) return;

            totalCoinsText.text = GameSessionManager.Instance.totalCoins.ToString();
            bestScoreText.text = GameSessionManager.Instance.bestScore.ToString();
        }
    }
}