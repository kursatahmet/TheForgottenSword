// The boss's jump attack (evade_1 animation) component.
// It carries the same logic as EnemyAoEAttack (does not enter the CombatResolver/hitbox chain, can be
// avoided with a dodge) but is kept as a separate class: Animation Events in Unity fire on ALL components
// on the GameObject that have a method with the SAME name. Because the Spell (skill_2) and Jump (evade_1)
// attacks live on the same boss GameObject, if they shared EnemyAoEAttack's CastAreaAttack() method there
// would be a risk of one applying damage when the other plays. That is why a separate class with separate
// method names (Land/OnAttackEnd) was chosen.

using System.Collections.Generic;
using UnityEngine;

public class BossJumpAttack : MonoBehaviour
{
    [Header("Jump Area Attack Settings")]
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
    /// Animation event: called the moment the boss touches the ground.
    /// Applies damage directly to all targets within the radius without entering clash resolution.
    /// </summary>
    public void Land()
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
    /// Animation event: called when the jump attack animation ends.
    /// </summary>
    public void OnAttackEnd()
    {
        if (combatHandler != null)
            combatHandler.EndAttack();
    }
}
