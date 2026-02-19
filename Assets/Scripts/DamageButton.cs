using UnityEngine;

public class DamageButton : HealthButton
{
    [SerializeField] private int _damageAmount = 10;

    protected override int GetEffectAmount() => _damageAmount;

    protected override void ApplyEffect(int amount)
    {
        _health.TakeDamage(amount);
    }
}