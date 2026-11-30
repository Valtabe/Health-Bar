using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Slider _healthSlider;

    private void OnEnable()
    {
        _health.HealthChange += ChangeCurrentVolume;
    }

    private void OnDisable()
    {
        _health.HealthChange -= ChangeCurrentVolume;
    }

    private void ChangeCurrentVolume(float currentHealth, float maxHealth)
    {
        _healthSlider.maxValue = maxHealth;
        _healthSlider.value = currentHealth;
    }
}
