using UnityEngine;

namespace Code.MainMenu
{
    public class MusicManager : MonoBehaviour
    {
        public static MusicManager Instance;

        private AudioSource audioSource;

        private float volume = 1f;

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

            audioSource = GetComponent<AudioSource>();
        }

        private void Start()
        {
            SetVolume(PlayerPrefs.GetFloat("musicVolume", 1f));

            if (audioSource.isPlaying) return;
            audioSource.loop = true;
            audioSource.Play();
        }

        public void SetVolume(float value)
        {
            volume = Mathf.Clamp01(value);

            if (audioSource != null)
                audioSource.volume = volume;

            PlayerPrefs.SetFloat("musicVolume", volume);
        }

        public float GetVolume()
        {
            return volume;
        }
    }
}