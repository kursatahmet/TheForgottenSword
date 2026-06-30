using UnityEngine;

[CreateAssetMenu(fileName = "InfantryAttackStrategy", menuName = "AttackStrategy/InfantryAttackStrategy")]
public class InfantryAttackStrategy : AttackStrategy
{
    public override void Execute(IDamageable target, Transform attacker, float damageMultiplier = 1f)
    {
        if (target.TakeDamage(damage * damageMultiplier, attacker))
            ApplyKnockback(target, attacker);
    }
}
