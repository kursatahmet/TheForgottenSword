// Component that applies a timed push to the Rigidbody2D when damage is taken.
// During the push, movement scripts (PlayerMovement, Chase/Patrol/MaintainDistance/TacticMovement)
// must check the IsKnockedBack flag so they don't overwrite rb.linearVelocity.

using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Knockback : MonoBehaviour
{
    [SerializeField] private EnemyCombatHandler enemyCombatHandler;

    private Rigidbody2D rb;
    private Coroutine knockbackRoutine;

    public bool IsKnockedBack { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (enemyCombatHandler == null)
            enemyCombatHandler = GetComponent<EnemyCombatHandler>();
    }

    /// <summary>
    /// Applies a timed physics push in the given direction. If the target is already stunned
    /// (EnemyCombatHandler.IsStunned) the new push is suppressed.
    /// </summary>
    public void ApplyKnockback(Vector2 direction, float force, float duration)
    {
        if (force <= 0f || duration <= 0f) return;
        if (enemyCombatHandler != null && enemyCombatHandler.IsStunned) return;

        if (knockbackRoutine != null)
            StopCoroutine(knockbackRoutine);

        knockbackRoutine = StartCoroutine(KnockbackRoutine(direction.normalized * force, duration));
    }

    private IEnumerator KnockbackRoutine(Vector2 velocity, float duration)
    {
        IsKnockedBack = true;
        rb.linearVelocity = velocity;

        yield return new WaitForSeconds(duration);

        rb.linearVelocityX = 0f;
        IsKnockedBack = false;
        knockbackRoutine = null;
    }

    /// <summary>
    /// Immediately interrupts the ongoing push and zeroes the velocity (e.g. on death).
    /// </summary>
    public void Stop()
    {
        if (knockbackRoutine != null)
            StopCoroutine(knockbackRoutine);

        knockbackRoutine = null;
        IsKnockedBack = false;
        rb.linearVelocity = Vector2.zero;
    }
}
