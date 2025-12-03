using UnityEngine;
using UnityEngine.UI;

namespace Code.MainMenu
{
    public class FlagLanguageSelector : MonoBehaviour
    {
        public Button btnEnglish;
        public Button btnUkrainian;

        private void Start()
        {
            if (LanguageManager.Instance != null)
            {
                LanguageManager.Instance.OnLanguageChanged += UpdateButtonVisuals;
                UpdateButtonVisuals();
            }

            btnEnglish.onClick.AddListener(() =>
            {
                LanguageManager.Instance?.SetLanguage(LanguageManager.Language.English);
            });

            btnUkrainian.onClick.AddListener(() =>
            {
                LanguageManager.Instance?.SetLanguage(LanguageManager.Language.Ukrainian);
            });
        }

        private void OnDestroy()
        {
            if (LanguageManager.Instance != null)
                LanguageManager.Instance.OnLanguageChanged -= UpdateButtonVisuals;
        }

        private void UpdateButtonVisuals()
        {
            if (LanguageManager.Instance == null) return;

            Color activeColor = Color.white;
            Color inactiveColor = new Color(1f, 1f, 1f, 0.8f);

            if (LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.English)
            {
                btnEnglish.image.color = activeColor;
                btnUkrainian.image.color = inactiveColor;
            }
            else
            {
                btnEnglish.image.color = inactiveColor;
                btnUkrainian.image.color = activeColor;
            }
        }
    }
}