// Boss-specific derivative of EnemyCombatHandler.
// Does not use a telegraph (the boss has no wind-up animation); it goes straight into the attack.
// Instead of an instant stun on a parry, it keeps a counter: after a certain number of consecutive
// parries it stuns the boss (shown with a reused "Stun" state in the Animator, separate from the actual death clip).

using UnityEngine;

public class BossCombatHandler : EnemyCombatHandler
{
    [Header("Boss Parry Settings")]
    [Tooltip("Number of consecutive parries required to stun the boss")]
    [SerializeField] private int parriesBeforeStun = 3;

    [Tooltip("Stun duration applied when the parry counter reaches the threshold (seconds)")]
    [SerializeField] private float comboStunDuration = 2.0f;

    private int parryCount;

    /// <summary>
    /// Goes straight into the attack state without waiting for a telegraph. Shorthand for StartAttack(AttackType.Normal) for the basic strike.
    /// </summary>
    public override void StartNormalAttack()
    {
        StartAttack(AttackType.Normal);
    }

    /// <summary>
    /// Goes straight into an attack of the given type (no telegraph). The combo system calls it with
    /// Normal (Basic Strike) or AoE (Spell) depending on the step in the combo.
    /// </summary>
    public void StartAttack(AttackType type)
    {
        if (!CanAttack()) return;

        cooldownTimer = attackCooldown;
        currentAttack = type;
        isAttacking = true;
        hasAttackResolved = false;
    }

    public override void HandleResult(CombatResult result, float stunDuration = 0f)
    {
        RaiseAttackResolved(result);

        if (result != CombatResult.Parry) return;

        MarkParried();

        parryCount++;
        if (parryCount < parriesBeforeStun) return;

        parryCount = 0;
        ApplyStun(comboStunDuration);
    }
}
