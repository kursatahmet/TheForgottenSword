using UnityEngine;

public abstract class AttackStrategy : ScriptableObject
{
    [SerializeField] protected float damage;

    [Header("Knockback")]
    [Tooltip("The push force applied to the target. If 0, no knockback is applied.")]
    [SerializeField] protected float knockbackForce = 0f;
    [Tooltip("How many seconds the push suppresses movement control")]
    [SerializeField] protected float knockbackDuration = 0.15f;

    public abstract void Execute(IDamageable target, Transform attacker, float damageMultiplier = 1f);

    /// <summary>
    /// If the target has a Knockback component, applies a push in the attacker->target direction.
    /// Should be called only when the damage was actually processed (not ignored by a dodge).
    /// </summary>
    protected void ApplyKnockback(IDamageable target, Transform attacker)
    {
        if (knockbackForce <= 0f) return;

        Component targetComponent = target as Component;
        if (targetComponent == null) return;

        Knockback knockback = targetComponent.GetComponentInParent<Knockback>();
        if (knockback == null) return;

        Vector2 offset = (Vector2)targetComponent.transform.position - (Vector2)attacker.position;
        Vector2 direction = offset.sqrMagnitude > 0.0001f ? offset.normalized : Vector2.right;

        knockback.ApplyKnockback(direction, knockbackForce, knockbackDuration);
    }
}
