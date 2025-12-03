using UnityEngine;
using System.Collections;

namespace Code
{
    [RequireComponent(typeof(Collider))]
    public class SlowTimePickup : MonoBehaviour
    {
        [Tooltip("Duration in seconds.")]
        public float duration = 5f;

        public float timeScaleMultiplier = 0.5f;

        private bool _picked;

        private static Coroutine _activeEffectCoroutine;
        private static float _originalTimeScale = 1f;
        private static float _originalFixedDeltaTime = 0.02f;

        private void Reset()
        {
            Collider c = GetComponent<Collider>();
            if (c != null) c.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_picked) return;

            if (!other.CompareTag("Player") && other.GetComponent<PlayerMovement>() == null) return;
            _picked = true;
            StartCoroutine(ApplySlowEffect());
            HideAndDeactivate();
        }

        private void HideAndDeactivate()
        {
            var renderers = GetComponentsInChildren<Renderer>();
            foreach (var r in renderers) r.enabled = false;
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = false;
        }

        private IEnumerator ApplySlowEffect()
        {
            if (_activeEffectCoroutine != null)
            {
                StopCoroutine(_activeEffectCoroutine);
                Time.timeScale = _originalTimeScale;
                Time.fixedDeltaTime = _originalFixedDeltaTime;
            }

            if (_activeEffectCoroutine == null)
            {
                _originalTimeScale = Time.timeScale;
                _originalFixedDeltaTime = Time.fixedDeltaTime;
            }

            Time.timeScale = Mathf.Clamp01(timeScaleMultiplier);
            Time.fixedDeltaTime = 0.02f * Time.timeScale;

            _activeEffectCoroutine = StartCoroutine(SlowEffectTimer());

            yield return new WaitForSecondsRealtime(duration);

            Time.timeScale = _originalTimeScale;
            Time.fixedDeltaTime = _originalFixedDeltaTime;

            _activeEffectCoroutine = null;

            Destroy(gameObject);
        }

        private IEnumerator SlowEffectTimer()
        {
            yield return new WaitForSecondsRealtime(duration);

            Time.timeScale = _originalTimeScale;
            Time.fixedDeltaTime = _originalFixedDeltaTime;
            _activeEffectCoroutine = null;
        }
    }
}