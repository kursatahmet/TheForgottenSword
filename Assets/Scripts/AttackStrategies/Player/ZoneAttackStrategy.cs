using UnityEngine;

[CreateAssetMenu(fileName = "ZoneAttackStrategy", menuName = "AttackStrategy/ZoneAttackStrategy")]
public class ZoneAttackStrategy : AttackStrategy
{
    public override void Execute(IDamageable target, Transform attacker, float damageMultiplier = 1f)
    {
        if (target.TakeDamage(damage * damageMultiplier, attacker))
            ApplyKnockback(target, attacker);
    }
}
