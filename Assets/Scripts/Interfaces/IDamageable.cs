using UnityEngine;

public readonly struct DamageInfo
{
    public readonly float Amount;
    public readonly Vector2 SourcePosition;
    public readonly Vector2 KnockbackDirection;
    public readonly float KnockbackForce;
    public readonly GameObject SourceOwner;

    public DamageInfo(
        float amount,
        Vector2 sourcePosition,
        Vector2 knockbackDirection,
        float knockbackForce = 0f,
        GameObject sourceOwner = null)
    {
        Amount = amount;
        SourcePosition = sourcePosition;
        KnockbackDirection = knockbackDirection;
        KnockbackForce = knockbackForce;
        SourceOwner = sourceOwner;
    }
}

public interface IDamageable
{
    bool TakeDamage(DamageInfo info);
    bool IsDead { get; }
}

public static class DamageDealer
{
    public static bool TryDealDamage(Component hitCollider, DamageInfo info, out IDamageable target)
    {
        target = null;
        if (!hitCollider) return false;

        target = hitCollider.GetComponentInParent<IDamageable>();
        if (target == null || target.IsDead) return false;

        return target.TakeDamage(info);
    }
}
