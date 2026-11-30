using TMPro;
using UnityEngine;

public class TextHealthIndicator : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private TextMeshProUGUI _healthText;

    private string _divider = "/";

    private void OnEnable()
    {
        _health.HealthChange += ChangeHealth;
    }

    private void OnDisable()
    {
        _health.HealthChange -= ChangeHealth;
    }

    private void ChangeHealth(float currentHealth, float maxHealth)
    {
        _healthText.text = $"{currentHealth}{_divider}{maxHealth}";
    }
}
