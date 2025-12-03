using TMPro;
using UnityEngine;

namespace Code.MainMenu
{
    public class LocalizedText : MonoBehaviour
    {
        public string englishText;
        public string ukrainianText;

        private TMP_Text textMesh;

        private void Awake()
        {
            textMesh = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            if (LanguageManager.Instance == null) return;
            LanguageManager.Instance.OnLanguageChanged += UpdateText;
            UpdateText();
        }

        private void OnDisable()
        {
            if (LanguageManager.Instance != null)
                LanguageManager.Instance.OnLanguageChanged -= UpdateText;
        }

        private void UpdateText()
        {
            if (LanguageManager.Instance == null) return;

            textMesh.text = LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.English
                ? englishText
                : ukrainianText;
        }
    }
}