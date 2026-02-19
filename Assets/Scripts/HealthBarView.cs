using UnityEngine;
using UnityEngine.UI;

public class HealthBarView : HealthView
{
    [SerializeField] private Slider _healthBar;

    private void Start()
    {
        if (_health != null)
        {
            OnHealthChanged(_health.CurrentHealth);
        }
    }

    protected override void OnHealthChanged(int currentHealth)
    {
        if (_healthBar != null)
        {
            float normalized = (float)currentHealth / _health.MaxHealth;
            _healthBar.value = normalized;
        }
    }
}
