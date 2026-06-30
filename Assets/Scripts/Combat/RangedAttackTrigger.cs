// Called by Animation Events in the attack animation of ranged enemies such as the Archer.
// Not tied to the AttackHitbox/parry-counter clash system; it fires the arrow directly through the strategy.

using System.Collections.Generic;
using UnityEngine;

public class RangedAttackTrigger : MonoBehaviour
{
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private EnemyCombatHandler enemyCombatHandler;

    private readonly List<Collider2D> overlapResults = new(4);
    private ContactFilter2D contactFilter;

    private void Awake()
    {
        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(enemyController.PlayerLayer);
        contactFilter.useTriggers = false;
    }

    /// <summary>
    /// Animation event: called the moment the arrow is fired.
    /// Finds the player in range and runs the strategy (e.g. FlatArrowStrategy) directly.
    /// </summary>
    public void FireArrow()
    {
        if (enemyController == null || enemyController.strategy == null) return;

        int hitCount = Physics2D.OverlapCircle(
            enemyController.transform.position,
            enemyController.AttackRange,
            contactFilter,
            overlapResults);

        for (int i = 0; i < hitCount; i++)
        {
            IDamageable target = overlapResults[i].GetComponentInParent<IDamageable>();
            if (target != null)
            {
                enemyController.strategy.Execute(target, enemyController.transform);
                break;
            }
        }
    }

    /// <summary>
    /// Animation event: called when the attack animation ends.
    /// </summary>
    public void OnAttackEnd()
    {
        if (enemyCombatHandler != null)
            enemyCombatHandler.EndAttack();
    }
}
