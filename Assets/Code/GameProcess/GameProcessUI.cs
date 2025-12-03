using Code.MainMenu;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace Code
{
    public class GameProcessUI : MonoBehaviour
    {
        public GameObject settingsPanel;
        public GameObject gameOverPanel;
        public GameObject settingsButton;

        [Header("Values UI")]
        [SerializeField] private GameObject values;

        [Header("Game Over UI")]
        [SerializeField] private TMP_Text gameOverScoreText;
        [SerializeField] private TMP_Text gameOverCoinsText;

        private bool _isPaused;
        private bool _isGameOver;

        public void ToggleSettings()
        {
            if (_isGameOver) return;

            _isPaused = !_isPaused;
            settingsPanel.SetActive(_isPaused);
            settingsButton.SetActive(!_isPaused);

            Time.timeScale = _isPaused ? 0f : 1f;
        }

        public void ShowGameOver()
        {
            if (_isGameOver) return;
            _isGameOver = true;

            GameSessionManager.Instance.AddDeath();

            if (GameSessionManager.Instance.totalDeaths % 5 == 0)
            {
                if (UnityAdsManager.Instance != null)
                {
                    UnityAdsManager.Instance.ShowInterstitialAd();
                }
            }

            GameSessionManager.Instance.CompleteGameSession();

            UpdateGameOverUI();

            gameOverPanel.SetActive(true);
            settingsButton.SetActive(false);
            values.SetActive(false);

            Time.timeScale = 0f;
        }



        private void UpdateGameOverUI()
        {
            gameOverScoreText.text = GameSessionManager.Instance.sessionScore.ToString();
            gameOverCoinsText.text = GameSessionManager.Instance.sessionCoins.ToString();
        }

        public void RestartGame()
        {
            GameSessionManager.Instance.ResetSessionData();

            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }

        public void QuitToMainMenu()
        {
            ReturnToMainMenu();
        }
    }
}
