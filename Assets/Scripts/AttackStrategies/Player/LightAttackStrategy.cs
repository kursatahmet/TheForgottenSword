using UnityEngine;

[CreateAssetMenu(fileName = "LightAttackStrategy", menuName = "AttackStrategy/LightAttackStrategy")]
public class LightAttackStrategy : AttackStrategy
{
    public override void Execute(IDamageable target, Transform attacker, float damageMultiplier = 1f)
    {
        if (target.TakeDamage(damage * damageMultiplier, attacker))
            ApplyKnockback(target, attacker);
    }
}
