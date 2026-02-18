using UnityEngine;

public class HealthTester : MonoBehaviour
{
    [SerializeField] private Health _health;

    [SerializeField] private int _damageAmount = 10;
    [SerializeField] private int _healAmount = 10;

    public void Damage()
    {
        if (_health != null)
        {
            _health.TakeDamage(_damageAmount);
        }
    }

    public void Heal()
    {
        if (_health != null)
        {
            _health.Heal(_healAmount);
        }
    }
}