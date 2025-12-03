using System;
using UnityEngine;

namespace Code.MainMenu
{
    [DefaultExecutionOrder(-100)]
    public class LanguageManager : MonoBehaviour
    {
        public static LanguageManager Instance;

        public enum Language { English, Ukrainian }
        public Language CurrentLanguage = Language.English;

        public event Action OnLanguageChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);

                if (PlayerPrefs.HasKey("lang"))
                    CurrentLanguage = (Language)PlayerPrefs.GetInt("lang");

                OnLanguageChanged?.Invoke();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void SetLanguage(Language lang)
        {
            if (CurrentLanguage == lang) return;
            CurrentLanguage = lang;
            PlayerPrefs.SetInt("lang", (int)lang);
            OnLanguageChanged?.Invoke();
        }
    }
}