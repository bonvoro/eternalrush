using UnityEngine;
using UnityEngine.Advertisements;

namespace Code.MainMenu
{
    public class UnityAdsManager : MonoBehaviour, 
        IUnityAdsInitializationListener, 
        IUnityAdsLoadListener, 
        IUnityAdsShowListener
    {
        public static UnityAdsManager Instance;

        [Header("Unity Ads Settings")]
        [SerializeField] private string androidGameId = "5996017";
        [SerializeField] private bool testMode = true;

        [Header("Ad Unit IDs")]
        [SerializeField] private string rewardedAdUnitId = "Rewarded_Android";
        [SerializeField] private string interstitialAdUnitId = "Interstitial_Android";

        [Header("Reward Settings")]
        [SerializeField] private int coinsReward = 50;

        private bool _isRewardedAdLoaded;
        private bool _isInterstitialAdLoaded;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Advertisement.Initialize(androidGameId, testMode, this);
            }
            else Destroy(gameObject);
        }

        #region Rewarded Ads
        public void LoadRewardedAd() => Advertisement.Load(rewardedAdUnitId, this);
        public void ShowRewardedAd()
        {
            if (_isRewardedAdLoaded) Advertisement.Show(rewardedAdUnitId, this);
            else LoadRewardedAd();
        }
        #endregion

        #region Interstitial Ads
        public void LoadInterstitialAd() => Advertisement.Load(interstitialAdUnitId, this);
        public void ShowInterstitialAd()
        {
            if (_isInterstitialAdLoaded) Advertisement.Show(interstitialAdUnitId, this);
            else LoadInterstitialAd();
        }
        #endregion

        #region IUnityAdsInitializationListener
        public void OnInitializationComplete()
        {
            Debug.Log("Unity Ads ініціалізовано");
            LoadRewardedAd();
            LoadInterstitialAd();
        }
        public void OnInitializationFailed(UnityAdsInitializationError error, string message)
        {
            Debug.LogError($"Помилка ініціалізації Unity Ads: {error} - {message}");
        }
        #endregion

        #region IUnityAdsLoadListener
        public void OnUnityAdsAdLoaded(string adUnitId)
        {
            if (adUnitId == rewardedAdUnitId) _isRewardedAdLoaded = true;
            if (adUnitId == interstitialAdUnitId) _isInterstitialAdLoaded = true;
            Debug.Log($"Реклама завантажена: {adUnitId}");
        }
        public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message)
        {
            if (adUnitId == rewardedAdUnitId) _isRewardedAdLoaded = false;
            if (adUnitId == interstitialAdUnitId) _isInterstitialAdLoaded = false;
            Debug.LogError($"Помилка завантаження реклами {adUnitId}: {error} - {message}");
        }
        #endregion

        #region IUnityAdsShowListener
        public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message)
        {
            Debug.LogError($"Помилка показу реклами {adUnitId}: {error} - {message}");
            if (adUnitId == rewardedAdUnitId) LoadRewardedAd();
            if (adUnitId == interstitialAdUnitId) LoadInterstitialAd();
        }
        public void OnUnityAdsShowStart(string adUnitId) { }
        public void OnUnityAdsShowClick(string adUnitId) { }

        public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState)
        {
            if (adUnitId == rewardedAdUnitId)
            {
                _isRewardedAdLoaded = false;
                LoadRewardedAd();
                if (showCompletionState == UnityAdsShowCompletionState.COMPLETED || testMode)
                    GiveReward();
            }

            if (adUnitId != interstitialAdUnitId) return;
            _isInterstitialAdLoaded = false;
            LoadInterstitialAd();
        }
        #endregion

        private void GiveReward()
        {
            if (GameSessionManager.Instance == null) return;
            GameSessionManager.Instance.totalCoins += coinsReward;
            GameSessionManager.Instance.SavePlayerData();
            Debug.Log($"Нагорода видана: +{coinsReward} монет!");

            if (MainMenuUIManager.Instance != null)
                MainMenuUIManager.Instance.UpdateUI();
        }

    }
}
