// Script that opens/closes the hitbox during attack animations and notifies the handler when the attack ends.
// Called through animation events.

using UnityEngine;

public class HitBoxTrigger : MonoBehaviour
{
    [SerializeField] private Collider2D hitboxCollider;

    [Header("Attack Owner's Handler (one must be assigned)")]
    [SerializeField] private PlayerCombatHandler playerCombatHandler;
    [SerializeField] private EnemyCombatHandler enemyCombatHandler;

    private void OnEnable()
    {
        // If the attack is cancelled (when the player is hit and the Hurt animation interrupts the attack),
        // the attack clip's HitBoxDisable/OnAttackEnd events may never fire, so the lingering hitbox
        // collider is disabled here.
        if (playerCombatHandler != null)
            playerCombatHandler.OnAttackCancelled += HitBoxDisable;
    }

    private void OnDisable()
    {
        if (playerCombatHandler != null)
            playerCombatHandler.OnAttackCancelled -= HitBoxDisable;
    }

    /// <summary>
    /// Animation event: enables the hitbox. Called on the hit frame of the attack animation.
    /// </summary>
    public void HitBoxEnable()
    {
        HitBoxColliderActive(true);
    }

    /// <summary>
    /// Animation event: disables the hitbox. Called when the hit window closes.
    /// </summary>
    public void HitBoxDisable()
    {
        HitBoxColliderActive(false);
    }

    /// <summary>
    /// Animation event: called when the attack animation ends.
    /// Notifies the handler that the attack is over and disables the hitbox.
    /// </summary>
    public void OnAttackEnd()
    {
        HitBoxColliderActive(false);

        if (playerCombatHandler != null)
            playerCombatHandler.EndAttack();

        if (enemyCombatHandler != null)
            enemyCombatHandler.EndAttack();
    }

    private void HitBoxColliderActive(bool active)
    {
        hitboxCollider.enabled = active;

        if (active)
        {
            AttackHitbox attackHitbox = hitboxCollider.GetComponent<AttackHitbox>();
            if (attackHitbox != null)
                attackHitbox.ResetHitTracking();
        }
    }
}