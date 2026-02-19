using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SmoothHealthBarView : HealthView
{
    [SerializeField] private Slider _smoothHealthBar;
    [SerializeField] private float _smoothTime = 0.5f;

    private Coroutine _smoothCoroutine;

    private void Start()
    {
        if (_health != null)
        {
            _smoothHealthBar.value = (float)_health.CurrentHealth / _health.MaxHealth;
        }
    }

    protected override void OnHealthChanged(int currentHealth)
    {
        if (_smoothCoroutine != null)
            StopCoroutine(_smoothCoroutine);

        _smoothCoroutine = StartCoroutine(SmoothChange(currentHealth));
    }

    private IEnumerator SmoothChange(int targetHealth)
    {
        float targetNormalized = (float)targetHealth / _health.MaxHealth;
        float startNormalized = _smoothHealthBar.value;
        float elapsedTime = 0f;

        while (elapsedTime < _smoothTime)
        {
            elapsedTime += Time.deltaTime;

            float t = elapsedTime / _smoothTime;
            _smoothHealthBar.value = Mathf.Lerp(startNormalized, targetNormalized, t);

            yield return null;
        }

        _smoothHealthBar.value = targetNormalized;
        _smoothCoroutine = null;
    }
}