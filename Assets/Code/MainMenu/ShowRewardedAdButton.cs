using UnityEngine;

namespace Code.MainMenu
{
    public class ShowRewardedAdButton : MonoBehaviour
    {
        public void OnClickShowAd()
        {
            if (UnityAdsManager.Instance != null)
                UnityAdsManager.Instance.ShowRewardedAd();
        }
    }
}