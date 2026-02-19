using UnityEngine;
using UnityEngine.UI;

public abstract class HealthButton : MonoBehaviour
{
    [SerializeField] protected Health _health;
    [SerializeField] private Button _button;

    protected virtual void OnEnable()
    {
        if (_button != null)
            _button.onClick.AddListener(OnButtonClick);
    }

    protected virtual void OnDisable()
    {
        if (_button != null)
            _button.onClick.RemoveListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        if (_health != null)
            ApplyEffect(GetEffectAmount());
    }

    protected abstract int GetEffectAmount();

    protected abstract void ApplyEffect(int amount);
}