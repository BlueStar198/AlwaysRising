using UnityEngine;

public class DamageDummy : MonoBehaviour, IDamageable
{
    [Header("Status")]
    [Tooltip("Vida maxima do alvo de teste.")]
    [Min(1f)] [SerializeField] private float maxHealth = 999f;

    private float _currentHealth;

    private void Awake()
    {
        _currentHealth = maxHealth;
    }

    public bool TakeDamage(DamageInfo info)
    {
        if (IsDead || info.Amount <= 0f) return false;

        _currentHealth = Mathf.Max(0f, _currentHealth - info.Amount);
        Debug.Log($"[DamageDummy] Hit by {info.SourceOwner?.name} | Damage: {info.Amount} | Dir: {info.KnockbackDirection}", this);
        return true;
    }

    public bool IsDead => _currentHealth <= 0f;
}
