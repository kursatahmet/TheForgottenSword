// Script that takes the player's attack commands from input and forwards them to the CombatHandler and Animator.
// Exposes the strategy selection to AttackHitbox; damage is calculated at the moment of the hitbox.

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Strategies")]
    [SerializeField] private LightAttackStrategy lightAttackStrategy;
    [SerializeField] private HeavyAttackStrategy heavyAttackStrategy;
    [SerializeField] private ZoneAttackStrategy zoneAttackStrategy;

    [Header("Combat")]
    [SerializeField] private PlayerCombatHandler combatHandler;
     /// <summary>
    /// Returns the active strategy based on the current attack type.
    /// Used by AttackHitbox to apply damage.
    /// </summary>
    public AttackStrategy GetCurrentStrategy()
    {
        if (combatHandler == null) return null;

        return combatHandler.CurrentAttack switch
        {
            AttackType.Light => lightAttackStrategy,
            AttackType.Heavy => heavyAttackStrategy,
            AttackType.AoE   => zoneAttackStrategy,
            _ => null
        };
    }

    public void OnLightAttack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (GamePauseManager.IsPaused) return;
        if (combatHandler == null || !combatHandler.CanPerformAttack()) return;

        combatHandler.StartLightAttack();
    }

    public void OnHeavyAttack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (GamePauseManager.IsPaused) return;
        if (combatHandler == null || !combatHandler.CanPerformAttack()) return;

        combatHandler.StartHeavyAttack();
    }

    public void OnZoneAttack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (GamePauseManager.IsPaused) return;
        if (combatHandler == null || !combatHandler.CanPerformAttack()) return;

        combatHandler.StartAoEAttack();
    }
}
