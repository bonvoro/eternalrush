using UnityEngine;
using UnityEngine.Serialization;

namespace Code.MainMenu
{
    public class GameSessionManager : MonoBehaviour
    {
        public static GameSessionManager Instance;

        public int sessionCoins;
        public int totalCoins;
        public int sessionScore;
        public int totalScore;
        [FormerlySerializedAs("highScore")] public int bestScore;
        public float distanceTraveled;
        public int totalDeaths;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            LoadPlayerData();
        }
        
        public void AddDeath()
        {
            totalDeaths++;
            PlayerPrefs.SetInt("TotalDeaths", totalDeaths);
            PlayerPrefs.Save();
        }

        public void AddCoin()
        {
            sessionCoins++;
            totalCoins++;
            SavePlayerData();
        }

        public void UpdateDistance(float distance)
        {
            distanceTraveled = distance;
            sessionScore = Mathf.RoundToInt(distance);

            if (sessionScore > bestScore)
                bestScore = sessionScore;
        }

        public void CompleteGameSession()
        {
            totalScore += sessionScore;

            if (sessionScore > bestScore)
                bestScore = sessionScore;

            SavePlayerData();
        }

        public void ResetSessionData()
        {
            sessionCoins = 0;
            sessionScore = 0;
            distanceTraveled = 0;
        }

        public void SavePlayerData()
        {
            PlayerPrefs.SetInt("TotalCoins", totalCoins);
            PlayerPrefs.SetInt("TotalScore", totalScore);
            PlayerPrefs.SetInt("HighScore", bestScore);
            PlayerPrefs.Save();
        }

        public void LoadPlayerData()
        {
            totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
            totalScore = PlayerPrefs.GetInt("TotalScore", 0);
            bestScore = PlayerPrefs.GetInt("HighScore", 0);
        }
    }
}
