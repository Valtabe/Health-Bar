using UnityEngine;
using UnityEngine.UI;

public class Attacker : MonoBehaviour
{
    [SerializeField] private float _damage;
    [SerializeField] private Health _health;
    [SerializeField] private Button _attackButton;

    private void OnEnable()
    {
        _attackButton.onClick.AddListener(Attack);
    }

    private void OnDisable()
    {
        _attackButton.onClick.RemoveListener(Attack);
    }

    public void Attack()
    {
        _health.TakeDamage(_damage);
    }
}