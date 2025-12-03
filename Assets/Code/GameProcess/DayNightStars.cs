using UnityEngine;

namespace Code.GameProcess
{
    [RequireComponent(typeof(ParticleSystem))]
    public class DayNightStars : MonoBehaviour
    {
        public Light sun;
        public float showThreshold = 0.35f;
        public float hideThreshold = 0.65f;

        private ParticleSystem _starsParticleSystem;
        private bool _starsShouldBeVisible;

        private void Start()
        {
            _starsParticleSystem = GetComponent<ParticleSystem>();
            _starsShouldBeVisible = ShouldStarsBeVisible();
            UpdateStarsVisibility();
        }

        private void Update()
        {
            if (sun == null) return;

            bool shouldBeVisibleNow = ShouldStarsBeVisible();

            if (_starsShouldBeVisible == shouldBeVisibleNow) return;
            _starsShouldBeVisible = shouldBeVisibleNow;
            UpdateStarsVisibility();
        }

        private bool ShouldStarsBeVisible()
        {
            if (_starsShouldBeVisible)
            {
                return sun.intensity <= hideThreshold;
            }
            else
            {
                return sun.intensity < showThreshold;
            }
        }

        private void UpdateStarsVisibility()
        {
            if (_starsShouldBeVisible)
            {
                _starsParticleSystem.Play();
            }
            else
            {
                _starsParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
    }
}