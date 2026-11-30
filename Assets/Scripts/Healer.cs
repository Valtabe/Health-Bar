using UnityEngine;
using UnityEngine.UI;

public class Healer : MonoBehaviour
{
    [SerializeField] private float _healthValue;
    [SerializeField] private Health _health;
    [SerializeField] private Button _healButton;

    private void OnEnable()
    {
        _healButton.onClick.AddListener(Heal);
    }

    private void OnDisable()
    {
        _healButton.onClick.RemoveListener(Heal);
    }

    public void Heal()
    {
        _health.TakeHealth(_healthValue);
    }
}
