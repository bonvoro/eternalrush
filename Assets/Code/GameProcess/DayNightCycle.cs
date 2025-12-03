using UnityEngine;

namespace Code.GameProcess
{
    public class DayNightCycle : MonoBehaviour
    {
        public Light sun;
        public float dayDuration = 10f;

        private float _time;

        private void Start()
        {
            float startProgress = 0.5f;
            _time = startProgress * dayDuration;
        }

        private void Update()
        {
            if (sun == null) return;

            _time += Time.deltaTime;

            float dayProgress = (_time / dayDuration) % 1f;

            float sunAngle = Mathf.Lerp(-90f, 270f, dayProgress);
            sun.transform.rotation = Quaternion.Euler(sunAngle, -30f, 0f);
            
            float intensity = Mathf.Clamp01(Mathf.Cos((dayProgress - 0.5f) * Mathf.PI * 2) * 0.5f + 0.5f);
            sun.intensity = Mathf.Lerp(0.3f, 1f, intensity);

            float colorFactor = Mathf.Abs(Mathf.Cos((dayProgress - 0.5f) * Mathf.PI));
            Color dayColor = Color.white;
            Color dawnDuskColor = new Color(1f, 0.7f, 0.5f);
            Color nightColor = new Color(0.4f, 0.6f, 1f);

            if (sun.intensity < 0.5f)
            {
                float nightBlend = 1f - (sun.intensity / 0.5f);
                sun.color = Color.Lerp(dawnDuskColor, nightColor, nightBlend);
            }
            else
            {
                sun.color = Color.Lerp(dawnDuskColor, dayColor, colorFactor);
            }
        }
    }
}