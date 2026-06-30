// Handler that manages the player's attack, parry and counter state.
// Contains cooldown management and attack events.

using System;
using Reflex.Attributes;
using UnityEngine;

public class PlayerCombatHandler : MonoBehaviour
{
    [Header("Combat Resolver")]
    [SerializeField] private CombatResolver combatResolver;

    [Header("Cooldown Durations (seconds)")]
    [SerializeField] private float lightAttackCooldown = 0.4f;
    [SerializeField] private float heavyAttackCooldown = 1.0f;
    [SerializeField] private float aoeAttackCooldown = 1.5f;

    [Header("Stamina Costs")]
    [SerializeField] private float lightAttackStamina = 10f;
    [SerializeField] private float heavyAttackStamina = 25f;
    [SerializeField] private float aoeAttackStamina = 35f;

    [Inject] private PlayerStamina playerStamina;

    // Current attack state
    private AttackType currentAttack = AttackType.None;
    private float cooldownTimer;
    private bool isAttacking;

    /// <summary>
    /// Fired when an attack clash is resolved.
    /// The animation system can subscribe to this event.
    /// </summary>
    public event Action<CombatResult> OnAttackResolved;

    /// <summary>
    /// Fired when the attack is cancelled before completing (e.g. when the player is hit and the Hurt
    /// animation interrupts the attack clip). HitBoxTrigger subscribes to this event and disables
    /// the lingering hitbox collider.
    /// </summary>
    public event Action OnAttackCancelled;

    /// <summary>
    /// The player's current attack type.
    /// </summary>
    public AttackType CurrentAttack => currentAttack;

    /// <summary>
    /// Is the player currently attacking?
    /// </summary>
    public bool IsAttacking => isAttacking;

    /// <summary>
    /// Reference to the CombatResolver.
    /// </summary>
    public CombatResolver Resolver => combatResolver;

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    public void StartLightAttack()
    {
        if (!CanPerformAttack()) return;
        if (!TryConsumeStamina(lightAttackStamina)) return;
        BeginAttack(AttackType.Light, lightAttackCooldown);
    }

    public void StartHeavyAttack()
    {
        if (!CanPerformAttack()) return;
        if (!TryConsumeStamina(heavyAttackStamina)) return;
        BeginAttack(AttackType.Heavy, heavyAttackCooldown);
    }

    public void StartAoEAttack()
    {
        if (!CanPerformAttack()) return;
        if (!TryConsumeStamina(aoeAttackStamina)) return;
        BeginAttack(AttackType.AoE, aoeAttackCooldown);
    }

    /// <summary>
    /// Fires the event to notify the quest system on hits that land without a clash.
    /// </summary>
    public void NotifyAttackConnected()
    {
        OnAttackResolved?.Invoke(CombatResult.Hit);
    }

    /// <summary>
    /// Called when a projectile (arrow etc.) is parried during a light attack.
    /// </summary>
    public void NotifyProjectileParried()
    {
        OnAttackResolved?.Invoke(CombatResult.Parry);
    }

    /// <summary>
    /// Ends the attack. Called by the animation event.
    /// </summary>
    public void EndAttack()
    {
        currentAttack = AttackType.None;
        isAttacking = false;
    }

    /// <summary>
    /// Cancels the attack before it completes. Called (by PlayerAnimation) when the player is hit
    /// during an attack: it clears the attack state and, via OnAttackCancelled, ensures the lingering
    /// hitbox is disabled. Otherwise, because the attack clip's OnAttackEnd event never fires,
    /// IsAttacking stays true and the attack animation replays once the Hurt animation ends.
    /// </summary>
    public void CancelAttack()
    {
        currentAttack = AttackType.None;
        isAttacking = false;
        OnAttackCancelled?.Invoke();
    }

    /// <summary>
    /// Resolves the clash against the enemy handler and fires the result as an event.
    /// </summary>
    public CombatResult ResolveAgainst(EnemyCombatHandler enemyHandler)
    {
        if (combatResolver == null || enemyHandler == null)
            return CombatResult.None;

        CombatResult result = combatResolver.Resolve(currentAttack, enemyHandler.CurrentAttack);
        OnAttackResolved?.Invoke(result);
        return result;
    }

    /// <summary>
    /// Checks whether an attack can be performed.
    /// </summary>
    public bool CanPerformAttack()
    {
        return !isAttacking && cooldownTimer <= 0f;
    }

    private bool TryConsumeStamina(float cost)
    {
        if (playerStamina == null) return true;
        return playerStamina.TryConsume(cost);
    }

    private void BeginAttack(AttackType type, float cooldown)
    {
        currentAttack = type;
        isAttacking = true;
        cooldownTimer = cooldown;
    }
}
