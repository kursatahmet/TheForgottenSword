// ScriptableObject that resolves the attack clash between two combat handlers.
// Damage is defined in the strategies; this script only manages the result, stun durations and multipliers.

using UnityEngine;

[CreateAssetMenu(fileName = "CombatResolver", menuName = "Combat/Combat Resolver")]
public class CombatResolver : ScriptableObject
{
    [Header("Parry Settings")]
    [Tooltip("Enemy stun duration after a parry (seconds)")]
    [SerializeField] private float parryStunDuration = 1.0f;

    [Header("Counter Attack Settings")]
    [Tooltip("Enemy stun duration after a counter attack (seconds)")]
    [SerializeField] private float counterStunDuration = 1.5f;

    [Tooltip("Counter attack damage multiplier (strategy damage × this value)")]
    [SerializeField] private float counterDamageMultiplier = 2.0f;

    [Header("General Settings")]
    [Tooltip("If disabled, a Normal attack + Heavy encounter resolves as a plain Hit instead of CounterAttack")]
    [SerializeField] private bool allowCounterAttack = true;

    // Properties
    public float ParryStunDuration => parryStunDuration;
    public float CounterStunDuration => counterStunDuration;
    public float CounterDamageMultiplier => counterDamageMultiplier;

    /// <summary>
    /// Evaluates the player and enemy attack types and returns the clash result.
    /// </summary>
    public CombatResult Resolve(AttackType playerAttack, AttackType enemyAttack)
    {
        // If neither side is attacking there is no clash
        if (playerAttack == AttackType.None || enemyAttack == AttackType.None)
            return CombatResult.None;

        // Enemy Normal attack + Player Light → Parry
        if (enemyAttack == AttackType.Normal && playerAttack == AttackType.Light)
            return CombatResult.Parry;

        // Enemy Normal attack + Player Heavy → CounterAttack (plain Hit if allowCounterAttack is disabled)
        if (enemyAttack == AttackType.Normal && playerAttack == AttackType.Heavy && allowCounterAttack)
            return CombatResult.CounterAttack;

        // All other cases → normal hit
        return CombatResult.Hit;
    }

    /// <summary>
    /// Returns the strategy multiplier based on the result.
    /// Parry → 0 (no damage), Counter → counterDamageMultiplier, Hit → 1.
    /// </summary>
    public float GetDamageMultiplier(CombatResult result)
    {
        return result switch
        {
            CombatResult.Parry => 0f,
            CombatResult.CounterAttack => counterDamageMultiplier,
            CombatResult.Hit => 1f,
            _ => 0f
        };
    }
}
