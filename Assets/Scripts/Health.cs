using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable, IHealeable
{
    [SerializeField] private float _currentHealth;
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _minHealth;

    public event Action<float, float> HealthChange;

    private void Start()
    {
        _currentHealth = _maxHealth;
        HealthChange?.Invoke(_currentHealth, _maxHealth);
    }

    public void TakeDamage(float damageValue)
    {
        _currentHealth -= damageValue;

        if (_currentHealth < _minHealth)
        {
            _currentHealth = _minHealth;
        }

        HealthChange?.Invoke(_currentHealth, _maxHealth);
    }

    public void TakeHealth(float healthValue)
    {
        _currentHealth += healthValue;

        if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }

        HealthChange?.Invoke(_currentHealth, _maxHealth);
    }
}
