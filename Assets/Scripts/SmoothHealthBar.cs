using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SmoothHealthBar : MonoBehaviour
{
    [SerializeField] private float _changeValueDelay;
    [SerializeField] private float _changeValueDelta;
    [SerializeField] private Health _health;
    [SerializeField] private Slider _healthSlider;

    private WaitForSeconds _wait;
    private Coroutine _changeValueCoroutine;

    private void Start()
    {
        _wait = new WaitForSeconds(_changeValueDelay);
    }

    private void OnEnable()
    {
        _health.HealthChange += ChangeValue;
    }

    private void OnDisable()
    {
        _health.HealthChange -= ChangeValue;
    }

    private void ChangeValue(float currentHealth, float maxHealth)
    {
        Debug.Log("Изменилось здоровье");
        StopAllCoroutines();
        _healthSlider.maxValue = maxHealth;
        _changeValueCoroutine = StartCoroutine(ChangeCurrentVolumeSmooth(currentHealth));
    }

    private IEnumerator ChangeCurrentVolumeSmooth(float currentHealth)
    {
        while (_healthSlider.value != currentHealth)
        {
            yield return _wait;

            _healthSlider.value = Mathf.MoveTowards(_healthSlider.value, currentHealth, _changeValueDelta);
        }

        _changeValueCoroutine = null;
    }
}
