using UnityEngine;
using UnityEngine.UI;

public class HealthTextView : HealthView
{
    [SerializeField] private Text _healthText;

    protected override void OnHealthChanged(int currentHealth)
    {
        if (_healthText != null)
        {
            _healthText.text = $"{currentHealth}/{_health.MaxHealth}";
        }
    }

    private void Start()
    {

        if (_health != null)
        {
            OnHealthChanged(_health.CurrentHealth);
        }
    }
}