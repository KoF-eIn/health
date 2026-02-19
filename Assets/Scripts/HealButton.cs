using UnityEngine;

public class HealButton : HealthButton
{
    [SerializeField] private int _healAmount = 10;

    protected override int GetEffectAmount() => _healAmount;

    protected override void ApplyEffect(int amount)
    {
        _health.Heal(amount);
    }
}