using UnityEngine;

[CreateAssetMenu(fileName = "BossAttackStrategy", menuName = "AttackStrategy/BossAttackStrategy")]
public class BossAttackStrategy : AttackStrategy
{
    public override void Execute(IDamageable target, Transform attacker, float damageMultiplier = 1f)
    {
        if (target.TakeDamage(damage * damageMultiplier, attacker))
            ApplyKnockback(target, attacker);
    }
}
