using UnityEngine;
using UnityEngine.UI;

namespace Code.MainMenu
{
    public class MusicVolumeSlider : MonoBehaviour
    {
        public Slider slider;

        private void Awake()
        {
            if (slider == null)
                slider = GetComponent<Slider>();
        }

        private void Start()
        {
            if (slider == null)
            {
                Debug.LogError("MusicVolumeSlider: Slider не знайдено!");
                return;
            }

            float savedVolume = PlayerPrefs.GetFloat("musicVolume", 1f);

            slider.SetValueWithoutNotify(savedVolume);

            slider.onValueChanged.AddListener(OnVolumeChanged);
        }

        private void OnVolumeChanged(float value)
        {
            if (MusicManager.Instance != null)
                MusicManager.Instance.SetVolume(value);
        }
    }
}