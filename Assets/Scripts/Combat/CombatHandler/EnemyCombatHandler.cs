// Handler that manages the enemy's attack state and stun state.
// Contains the cooldown and stun coroutines.

using System;
using System.Collections;
using UnityEngine;

public class EnemyCombatHandler : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] protected float attackCooldown = 2.0f;

    [Header("Telegraph Settings")]
    [Tooltip("How long the enemy waits as 'preparing' before the attack animation starts")]
    [SerializeField] private float telegraphDuration = 0.5f;

    [Header("Dependencies")]
    [SerializeField] private EnemyHealth health;

    // The window (in seconds) during which a parry/counter encounter is considered "the same moment".
    // When two separate hitboxes (player + enemy) each resolve the same encounter, the second
    // resolution is detected as being within this window and ignored. Because the player's fastest
    // repeat attack (lightAttackCooldown ~0.4s) is longer than this window, a genuine follow-up hit
    // against a stunned enemy is not affected by it.
    private const float ParryResolveWindow = 0.15f;

    // Current attack state
    protected AttackType currentAttack = AttackType.None;
    protected float cooldownTimer;
    protected bool isAttacking;
    protected bool hasAttackResolved;
    private float lastParryResolveTime = -999f;
    private bool isStunned;
    private bool isTelegraphing;
    private bool isDead;
    private Coroutine stunRoutine;

    /// <summary>
    /// Fired when an attack clash is resolved.
    /// The animation system can subscribe to this event.
    /// </summary>
    public event Action<CombatResult> OnAttackResolved;

    /// <summary>
    /// Fired when the attack telegraph starts.
    /// Visual warning components (color/icon) subscribe to this event.
    /// </summary>
    public event Action OnTelegraphStart;

    /// <summary>
    /// Fired when the attack telegraph ends.
    /// </summary>
    public event Action OnTelegraphEnd;

    /// <summary>
    /// The enemy's current attack type. Read by the CombatResolver.
    /// </summary>
    public AttackType CurrentAttack => currentAttack;

    /// <summary>
    /// Is the enemy currently attacking?
    /// </summary>
    public bool IsAttacking => isAttacking;

    /// <summary>
    /// Has this attack's hit result (Hit/Parry/CounterAttack) already been determined?
    /// Because IsAttacking stays true until the attack animation's end event (OnAttackEnd) fires,
    /// this is used during that period (when the hit has already happened) to prevent a delayed
    /// player attack from resolving the same hit again as a Parry/CounterAttack.
    /// </summary>
    public bool HasAttackResolved => hasAttackResolved;

    /// <summary>
    /// Was this attack resolved as a Parry/CounterAttack very recently (within ParryResolveWindow)?
    /// Used to prevent two hitboxes from each resolving the same encounter (double effect/
    /// double hit); because the window is short, it does not block later genuine follow-up hits
    /// against a stunned enemy.
    /// </summary>
    public bool WasRecentlyParried => Time.time - lastParryResolveTime <= ParryResolveWindow;

    /// <summary>
    /// Is the enemy stunned?
    /// </summary>
    public bool IsStunned => isStunned;

    /// <summary>
    /// Is the enemy telegraphing an attack?
    /// </summary>
    public bool IsTelegraphing => isTelegraphing;

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    private void OnEnable()
    {
        if (health != null)
            health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        isDead = true;

        bool wasTelegraphing = isTelegraphing;

        StopAllCoroutines();

        isTelegraphing = false;
        isAttacking = false;
        isStunned = false;
        currentAttack = AttackType.None;

        if (wasTelegraphing)
            OnTelegraphEnd?.Invoke();
    }

    /// <summary>
    /// Starts a normal attack. First waits out the telegraph duration, then activates the
    /// attack animation/hitbox. Performs cooldown and stun checks.
    /// </summary>
    public virtual void StartNormalAttack()
    {
        if (!CanAttack()) return;

        cooldownTimer = attackCooldown;
        StartCoroutine(TelegraphThenAttackRoutine());
    }

    private IEnumerator TelegraphThenAttackRoutine()
    {
        isTelegraphing = true;
        OnTelegraphStart?.Invoke();

        yield return new WaitForSeconds(telegraphDuration);

        isTelegraphing = false;
        OnTelegraphEnd?.Invoke();

        currentAttack = AttackType.Normal;
        isAttacking = true;
        hasAttackResolved = false;
    }

    /// <summary>
    /// Ends the attack. Can be called by the animation event.
    /// </summary>
    public void EndAttack()
    {
        currentAttack = AttackType.None;
        isAttacking = false;
    }

    /// <summary>
    /// Marks that this attack's hit result (Hit/Parry/CounterAttack) has already been determined.
    /// AttackHitbox calls this the moment the enemy's hitbox first clashes with the player (regardless
    /// of the outcome); so even though IsAttacking is still true during the rest of the animation
    /// (recovery), the same hit cannot be evaluated as a clash a second time.
    /// </summary>
    public void MarkAttackResolved()
    {
        hasAttackResolved = true;
    }

    /// <summary>
    /// Marks that this attack was resolved as a Parry/CounterAttack: it both treats the result as
    /// determined (hasAttackResolved) and timestamps the resolution (for WasRecentlyParried).
    /// Both the base and derived HandleResult call this so the two hitboxes share the
    /// resolve-once protection.
    /// </summary>
    protected void MarkParried()
    {
        hasAttackResolved = true;
        lastParryResolveTime = Time.time;
    }

    /// <summary>
    /// Stuns the enemy for the given duration.
    /// Cancels the current attack and starts the stun coroutine.
    /// </summary>
    public void ApplyStun(float duration)
    {
        StopAllCoroutines();
        stunRoutine = StartCoroutine(StunRoutine(duration));
    }

    /// <summary>
    /// Ends the stun state early. Called by AttackHitbox when a stunned enemy is hit (at which point
    /// it is considered defenseless and can take damage).
    /// </summary>
    public void EndStun()
    {
        if (!isStunned) return;

        if (stunRoutine != null)
        {
            StopCoroutine(stunRoutine);
            stunRoutine = null;
        }

        isStunned = false;
    }

    /// <summary>
    /// Processes the clash result and fires events.
    /// Called by PlayerCombatHandler or CombatResolver.
    /// </summary>
    public virtual void HandleResult(CombatResult result, float stunDuration = 0f)
    {
        OnAttackResolved?.Invoke(result);

        if (result == CombatResult.Parry || result == CombatResult.CounterAttack)
        {
            MarkParried();
            ApplyStun(stunDuration);
        }
    }

    /// <summary>
    /// Triggers the OnAttackResolved event. Since events cannot be invoked outside the class they
    /// are declared in, this helper method is provided so derived classes can use it in their own
    /// HandleResult overrides.
    /// </summary>
    protected void RaiseAttackResolved(CombatResult result)
    {
        OnAttackResolved?.Invoke(result);
    }

    protected virtual bool CanAttack()
    {
        return !isDead && !isAttacking && !isTelegraphing && !isStunned && cooldownTimer <= 0f;
    }

    private IEnumerator StunRoutine(float duration)
    {
        bool wasTelegraphing = isTelegraphing;

        isStunned = true;
        isAttacking = false;
        isTelegraphing = false;
        currentAttack = AttackType.None;

        if (wasTelegraphing)
            OnTelegraphEnd?.Invoke();

        yield return new WaitForSeconds(duration);

        isStunned = false;
    }
}
