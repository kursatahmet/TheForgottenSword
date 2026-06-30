// The enemy's area attack component (e.g. the boss's Spell attack).
// It never enters the AttackHitbox/CombatResolver/parry-counter chain; via an animation event it
// applies damage directly to targets within the area. Therefore it cannot be parried, but it can be
// avoided thanks to PlayerHealth's mechanic of ignoring damage during a dodge.

using System.Collections.Generic;
using UnityEngine;

public class EnemyAoEAttack : MonoBehaviour
{
    [Header("Area Attack Settings")]
    [SerializeField] private AttackStrategy strategy;
    [SerializeField] private float radius = 3f;
    [SerializeField] private LayerMask targetLayer;

    [Header("Dependencies")]
    [SerializeField] private EnemyCombatHandler combatHandler;

    private readonly List<Collider2D> overlapResults = new(4);
    private ContactFilter2D contactFilter;

    private void Awake()
    {
        contactFilter = new ContactFilter2D();
        contactFilter.SetLayerMask(targetLayer);
        contactFilter.useTriggers = false;
    }

    /// <summary>
    /// Animation event: called the moment the attack deals damage.
    /// Applies damage directly to all targets within the radius without entering clash resolution.
    /// </summary>
    public void CastAreaAttack()
    {
        if (strategy == null) return;

        int hitCount = Physics2D.OverlapCircle(transform.position, radius, contactFilter, overlapResults);

        for (int i = 0; i < hitCount; i++)
        {
            IDamageable target = overlapResults[i].GetComponentInParent<IDamageable>();
            if (target != null)
                strategy.Execute(target, transform);
        }
    }

    /// <summary>
    /// Animation event: called when the attack animation ends.
    /// </summary>
    public void OnAttackEnd()
    {
        if (combatHandler != null)
            combatHandler.EndAttack();
    }
}
