using System.Collections;
using Reflex.Attributes;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : Health
{
    public event UnityAction OnHurt;
    public event UnityAction OnDeath;

    private static readonly WaitForSeconds DeathDelay = new(2f);

    [Inject] private PlayerHealth playerHealth;

    public override bool TakeDamage(float amount, Transform attacker)
    {
        OnHurt?.Invoke();
        return base.TakeDamage(amount, attacker);
    }

    protected override void Die()
    {
        StopMovement();
        IgnorePlayerCollision();
        IgnoreEnemyCollision();
        OnDeath?.Invoke();
        StartCoroutine(DeathRoutine());
    }

    // Immediately stops the AI and physics so the behavior graph / knockback does not override
    // movement while the death animation plays — the actual deactivation (base.Die) happens after DeathDelay.
    private void StopMovement()
    {
        BehaviorGraphAgent agent = GetComponent<BehaviorGraphAgent>();
        if (agent != null) agent.enabled = false;

        Knockback knockback = GetComponent<Knockback>();
        if (knockback != null) knockback.Stop();

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    // To prevent the corpse from physically blocking/pushing the player during the death animation,
    // marks all colliders to be ignored against the player's collider;
    // it does not change the Enemy/Player layers globally, it only affects this enemy instance.
    private void IgnorePlayerCollision()
    {
        if (playerHealth == null) return;

        Collider2D playerCollider = playerHealth.GetComponent<Collider2D>();
        if (playerCollider == null) return;

        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
            Physics2D.IgnoreCollision(col, playerCollider, true);
    }

    // Because the corpse stays solid during the death animation (DeathDelay), living enemies behind it
    // would collide with the corpse and fail to advance to their formation slot (in particular, in
    // BlockingStrategy, when the front infantry dies the one behind cannot enter attack range —
    // "approaching but not attacking"). So all of the corpse's colliders are also ignored against the
    // colliders of EVERY other enemy in the scene — same pattern as IgnorePlayerCollision, without
    // changing the global layer matrix, only for this corpse instance.
    private void IgnoreEnemyCollision()
    {
        Collider2D[] ownColliders = GetComponentsInChildren<Collider2D>();

        foreach (EnemyController other in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
        {
            if (other == null || other.gameObject == gameObject) continue;

            foreach (Collider2D otherCol in other.GetComponentsInChildren<Collider2D>())
                foreach (Collider2D ownCol in ownColliders)
                    Physics2D.IgnoreCollision(ownCol, otherCol, true);
        }
    }

    private IEnumerator DeathRoutine()
    {
        yield return DeathDelay;
        base.Die();
    }
}
