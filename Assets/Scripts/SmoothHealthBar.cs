using UnityEngine;
using UnityEngine.UI;

public class SmoothHealthBarView : HealthView
{
    [SerializeField] private Slider _smoothHealthBar;

    [SerializeField] private float _smoothSpeed = 5f;

    private float _targetNormalized;
    private float _currentNormalized;

    protected override void OnHealthChanged(int currentHealth)
    {
        _targetNormalized = (float)currentHealth / _health.MaxHealth;
    }

    private void Start()
    {
        if (_health != null)
        {
            _currentNormalized = (float)_health.CurrentHealth / _health.MaxHealth;
            _targetNormalized = _currentNormalized;
            _smoothHealthBar.value = _currentNormalized;
        }
    }

    private void Update()
    {
        if (_health == null || _smoothHealthBar == null) return;

        _currentNormalized = Mathf.MoveTowards(_currentNormalized, _targetNormalized, _smoothSpeed * Time.deltaTime);
        _smoothHealthBar.value = _currentNormalized;
    }
}