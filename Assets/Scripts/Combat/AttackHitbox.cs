// Script that detects the target when the attack hitbox is triggered and applies damage through the strategy.
// On a clash it determines the multiplier based on the CombatResolver result.
// Can be used on both player and enemy hitboxes.

using System.Collections.Generic;
using Reflex.Attributes;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    private static readonly Color ParryColor = Color.yellow;
    private static readonly Color CounterColor = new Color(1f, 0.4f, 0f);

    private const float NormalHitStopDuration = 0.04f;
    private const float ParryHitStopDuration = 0.05f;
    private const float CounterHitStopDuration = 0.08f;

    [SerializeField] private LayerMask targetLayer;

    [Header("If Player Hitbox")]
    [SerializeField] private PlayerCombatHandler playerCombatHandler;
    [SerializeField] private PlayerAttack playerAttack;

    [Header("If Enemy Hitbox")]
    [SerializeField] private EnemyCombatHandler enemyCombatHandler;
    [SerializeField] private EnemyController enemyController;

    [Header("Parry/Counter Effects (Particle/Sound)")]
    [SerializeField] private EffectData parryEffect;
    [SerializeField] private EffectData counterAttackEffect;

    [Inject] private PlayerProgression playerProgression;

    private Collider2D hitboxCollider;
    private ContactFilter2D contactFilter;
    private readonly HashSet<Collider2D> hitTargetsThisCycle = new();
    private readonly List<Collider2D> overlapResults = new();

    private void Awake()
    {
        hitboxCollider = GetComponent<Collider2D>();
        hitboxCollider.enabled = false;

        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(targetLayer);
        contactFilter.useTriggers = true;
        contactFilter.useLayerMask = true;
    }

    public void ResetHitTracking()
    {
        hitTargetsThisCycle.Clear();
    }

    private void FixedUpdate()
    {
        if (hitboxCollider == null || !hitboxCollider.enabled) return;

        overlapResults.Clear();
        hitboxCollider.Overlap(contactFilter, overlapResults);

        foreach (var other in overlapResults)
            ProcessHit(other);
    }

    private void ProcessHit(Collider2D other)
    {
        if ((targetLayer.value & (1 << other.gameObject.layer)) == 0) return;
        if (hitTargetsThisCycle.Contains(other)) return;

        IDamageable targetHealth = other.GetComponentInParent<IDamageable>();
        if (targetHealth == null) return;

        hitTargetsThisCycle.Add(other);

        // --- If the player is attacking ---
        if (playerCombatHandler != null)
        {
            HandlePlayerAttack(other, targetHealth);
            return;
        }

        // --- If the enemy is attacking ---
        if (enemyCombatHandler != null)
        {
            HandleEnemyAttack(other, targetHealth);
        }
    }

    private void HandlePlayerAttack(Collider2D target, IDamageable targetHealth)
    {
        AttackStrategy strategy = playerAttack != null ? playerAttack.GetCurrentStrategy() : null;
        if (strategy == null) return;

        CombatResolver resolver = playerCombatHandler.Resolver;
        Transform attacker = playerCombatHandler.transform;

        // Does the target have an EnemyCombatHandler? (used for the clash check)
        EnemyCombatHandler targetEnemyHandler = target.GetComponentInParent<EnemyCombatHandler>();

        float attackBonus = GetAttackPowerBonus();

        // If the enemy's attack (its hitbox clashing with the player) has already been resolved
        // (it either dealt damage to the player or was parried), treat it as a plain hit rather than
        // a clash even though IsAttacking may still be true during the remaining recovery of the animation.
        bool enemyAttackAlreadyResolved = targetEnemyHandler != null && targetEnemyHandler.HasAttackResolved;

        if (targetEnemyHandler != null && targetEnemyHandler.IsAttacking && !enemyAttackAlreadyResolved && resolver != null)
        {
            // Both sides are attacking → CombatResolver decides the outcome
            CombatResult result = playerCombatHandler.ResolveAgainst(targetEnemyHandler);
            float multiplier = resolver.GetDamageMultiplier(result);

            switch (result)
            {
                case CombatResult.Parry:
                    // No damage (multiplier = 0), the enemy gets stunned
                    targetEnemyHandler.HandleResult(result, resolver.ParryStunDuration);
                    ShowCombatEffects(LocalizationManager.Get("combat.parry"), attacker.position, targetEnemyHandler.transform.position, ParryColor, parryEffect);
                    HitStopManager.Instance?.DoHitStop(ParryHitStopDuration);
                    Debug.Log($"PARRY! Enemy was stunned for {resolver.ParryStunDuration}s.");
                    break;

                case CombatResult.CounterAttack:
                    // Strategy damage × counter multiplier + attack power bonus, the enemy gets stunned
                    strategy.Execute(targetHealth, attacker, multiplier);
                    ApplyAttackBonus(targetHealth, attacker, attackBonus * multiplier);
                    targetEnemyHandler.HandleResult(result, resolver.CounterStunDuration);
                    ShowCombatEffects(LocalizationManager.Get("combat.counter"), attacker.position, targetEnemyHandler.transform.position, CounterColor, counterAttackEffect);
                    HitStopManager.Instance?.DoHitStop(CounterHitStopDuration);
                    Debug.Log($"COUNTER ATTACK! ×{multiplier} damage + {resolver.CounterStunDuration}s stun.");
                    break;

                default:
                    // Normal hit → strategy damage × 1 + attack power bonus
                    strategy.Execute(targetHealth, attacker, multiplier);
                    ApplyAttackBonus(targetHealth, attacker, attackBonus * multiplier);
                    targetEnemyHandler.HandleResult(result, 0f);
                    HitStopManager.Instance?.DoHitStop(NormalHitStopDuration);
                    Debug.Log("HIT! Damage dealt to the enemy.");
                    break;
            }
        }
        else
        {
            // If the enemy's attack was just resolved (within ParryResolveWindow) as a Parry/CounterAttack
            // by the enemy's own hitbox, the player's hitbox should not apply a second normal hit/effect
            // for the same encounter (double resolution).
            // Because the window is short, it does not block later genuine hits against a stunned enemy.
            if (targetEnemyHandler != null && targetEnemyHandler.WasRecentlyParried) return;

            // The enemy is not attacking (may be stunned) → normal damage (×1) + attack power bonus
            strategy.Execute(targetHealth, attacker);
            ApplyAttackBonus(targetHealth, attacker, attackBonus);
            playerCombatHandler.NotifyAttackConnected();
            HitStopManager.Instance?.DoHitStop(NormalHitStopDuration);

            // Once a stunned enemy is hit it is considered defenseless → the stun ends early
            if (targetEnemyHandler != null && targetEnemyHandler.IsStunned)
                targetEnemyHandler.EndStun();

            Debug.Log("HIT! Damage dealt to the enemy.");
        }
    }

    private float GetAttackPowerBonus()
    {
        if (playerCombatHandler == null || playerProgression == null) return 0f;
        return playerProgression.GetStatBonus(StatType.AttackPower);
    }

    private void ApplyAttackBonus(IDamageable target, Transform attacker, float bonus)
    {
        if (bonus > 0f)
            target.TakeDamage(bonus, attacker);
    }

    private static void ShowCombatEffects(string text, Vector3 attackerPos, Vector3 targetPos, Color color, EffectData effect)
    {
        Vector3 midPoint = (attackerPos + targetPos) * 0.5f;
        FloatingCombatTextSpawner.Instance?.Show(text, midPoint, color);

        if (effect != null && EffectManager.Instance != null)
            EffectManager.Instance.PlayEffect(effect, midPoint);
    }

    private void HandleEnemyAttack(Collider2D target, IDamageable targetHealth)
    {
        AttackStrategy strategy = enemyController != null ? enemyController.strategy : null;
        if (strategy == null) return;

        Transform attacker = enemyCombatHandler.transform;

        // If the player's hitbox already resolved this same attack as a Parry/CounterAttack
        // (HandleResult -> hasAttackResolved=true), the enemy's own damaging hitbox should not
        // kick in here and deal damage to the player. Otherwise the player could take damage
        // despite the parry, because of the separate frames of the two hitboxes.
        if (enemyCombatHandler.HasAttackResolved) return;

        // Thanks to hitTargetsThisCycle this method runs only once against the player for this
        // hitbox-open window; so the moment we enter here the attack's outcome
        // (whether Hit/Parry/CounterAttack) is considered determined. Even if IsAttacking is still
        // true for the rest of the animation's recovery, this prevents a delayed player hit from
        // resolving this same attack again as a Parry/CounterAttack.
        enemyCombatHandler.MarkAttackResolved();

        // Does the target have a PlayerCombatHandler? (used for the clash check)
        PlayerCombatHandler targetPlayerHandler = target.GetComponentInParent<PlayerCombatHandler>();

        if (targetPlayerHandler != null && targetPlayerHandler.IsAttacking)
        {
            CombatResolver resolver = targetPlayerHandler.Resolver;
            if (resolver != null)
            {
                CombatResult result = targetPlayerHandler.ResolveAgainst(enemyCombatHandler);

                switch (result)
                {
                    case CombatResult.Parry:
                        // The player parried → enemy stunned, no damage to the player
                        enemyCombatHandler.HandleResult(result, resolver.ParryStunDuration);
                        ShowCombatEffects(LocalizationManager.Get("combat.parry"), attacker.position, targetPlayerHandler.transform.position, ParryColor, parryEffect);
                        HitStopManager.Instance?.DoHitStop(ParryHitStopDuration);
                        Debug.Log($"PARRY! Player parried, enemy stunned for {resolver.ParryStunDuration}s.");
                        return;

                    case CombatResult.CounterAttack:
                        // Player counter-attack → damage to the enemy (with the player's strategy) + stun
                        PlayerAttack targetPlayerAttack = target.GetComponentInParent<PlayerAttack>();
                        AttackStrategy playerStrategy = targetPlayerAttack != null ? targetPlayerAttack.GetCurrentStrategy() : null;
                        if (playerStrategy != null)
                        {
                            IDamageable enemyHealth = enemyCombatHandler.GetComponentInParent<IDamageable>();
                            float multiplier = resolver.GetDamageMultiplier(result);
                            if (enemyHealth != null)
                                playerStrategy.Execute(enemyHealth, targetPlayerHandler.transform, multiplier);
                        }
                        enemyCombatHandler.HandleResult(result, resolver.CounterStunDuration);
                        ShowCombatEffects(LocalizationManager.Get("combat.counter"), attacker.position, targetPlayerHandler.transform.position, CounterColor, counterAttackEffect);
                        HitStopManager.Instance?.DoHitStop(CounterHitStopDuration);
                        Debug.Log($"COUNTER! Enemy took ×{resolver.CounterDamageMultiplier} damage + {resolver.CounterStunDuration}s stun.");
                        return;
                }
            }
        }

        // No clash or normal hit → deal damage to the player (with the enemy's strategy)
        strategy.Execute(targetHealth, attacker);
        Debug.Log("Enemy dealt damage to the player.");
    }
}
