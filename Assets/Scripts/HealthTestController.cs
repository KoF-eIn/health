using UnityEngine;
using UnityEngine.UI;

public class HealthTestController : MonoBehaviour
{
    [SerializeField] private Health _health;

    [SerializeField] private Button _damageButton;
    [SerializeField] private Button _healButton;

    [SerializeField] private int _damageAmount = 10;
    [SerializeField] private int _healAmount = 10;

    private void Start()
    {
        if (_damageButton != null)
        {
            _damageButton.onClick.AddListener(OnDamageClicked);
        }

        if (_healButton != null)
        {
            _healButton.onClick.AddListener(OnHealClicked);
        }
    }

    private void OnDamageClicked()
    {
        if (_health != null)
        {
            _health.TakeDamage(_damageAmount);
        }
    }

    private void OnHealClicked()
    {
        if (_health != null)
        {
            _health.Heal(_healAmount);
        }
    }

    private void OnDestroy()
    {
        if (_damageButton != null)
        {
            _damageButton.onClick.RemoveListener(OnDamageClicked);
        }

        if (_healButton != null)
        {
            _healButton.onClick.RemoveListener(OnHealClicked);
        }
    }
}