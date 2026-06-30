using UnityEngine;

[CreateAssetMenu(fileName = "HeavyAttackStrategy", menuName = "AttackStrategy/HeavyAttackStrategy")]
public class HeavyAttackStrategy : AttackStrategy
{
    public override void Execute(IDamageable target, Transform attacker, float damageMultiplier = 1f)
    {
        if (target.TakeDamage(damage * damageMultiplier, attacker))
            ApplyKnockback(target, attacker);
    }
}
