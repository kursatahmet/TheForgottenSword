// Component that manages the boss's (Black Knight) animation state.
// black_knight.controller now works with the same logic as InfantryAnimator.controller: there are no
// Animator parameters/transitions, each clip is an independent, disconnected state. Therefore the
// state change is done not with SetTrigger but, like in EnemyAnimation, directly with Animator.CrossFade(hash)
// (via AnimationController.ChangeAnimation). CrossFade completely bypasses the transition graph and jumps
// instantly to the desired clip from whatever state it is in — this fully eliminates structural deadlocks
// such as the "death state having no exit transition" issue seen in the previous trigger + Any-State
// architecture (see plan/progress.md).

using System.Collections;
using UnityEngine;

public class BossAnimation : AnimationController
{
    [SerializeField] private BossCombatHandler combatHandler;
    [SerializeField] private EnemyHealth health;
    [SerializeField] private Rigidbody2D rb;

    private static readonly int Anim_Idle = Animator.StringToHash("idle_1");
    private static readonly int Anim_Run = Animator.StringToHash("run");
    private static readonly int Anim_NormalAttack = Animator.StringToHash("skill_1");
    private static readonly int Anim_AoEAttack = Animator.StringToHash("skill_2");
    private static readonly int Anim_JumpAttack = Animator.StringToHash("evade_1");
    private static readonly int Anim_Hurt = Animator.StringToHash("hit_1");
    private static readonly int Anim_Stun = Animator.StringToHash("hit_2");
    private static readonly int Anim_Death = Animator.StringToHash("death");

    private static readonly WaitForSeconds HurtTransitionDelay = new(0.1f);

    private bool isDead;
    private bool isHurting;
    private Coroutine hurtRoutine;

    private void Update()
    {
        if (isDead || isHurting) return;
        CheckAnimationState();
    }

    protected override void CheckAnimationState()
    {
        if (combatHandler != null && combatHandler.IsStunned)
        {
            ChangeAnimation(Anim_Stun);
            return;
        }

        if (combatHandler != null && combatHandler.IsAttacking)
        {
            ChangeAnimation(GetAttackHash(combatHandler.CurrentAttack));
            return;
        }

        if (rb != null && Mathf.Abs(rb.linearVelocity.x) > 0.1f)
            ChangeAnimation(Anim_Run);
        else
            ChangeAnimation(Anim_Idle);
    }

    private static int GetAttackHash(AttackType attack)
    {
        return attack switch
        {
            AttackType.AoE => Anim_AoEAttack,
            AttackType.Jump => Anim_JumpAttack,
            _ => Anim_NormalAttack
        };
    }

    private void HandleDeath()
    {
        isDead = true;
        isHurting = false;

        if (hurtRoutine != null)
        {
            StopCoroutine(hurtRoutine);
            hurtRoutine = null;
        }

        ChangeAnimation(Anim_Death);
    }

    private void HandleHurt()
    {
        // While the boss is playing its own attack animation (skill_1/skill_2/evade_1) or the stun
        // visual (hit_2), the hurt reaction is suppressed ("hyper armor"); otherwise a CrossFade to hit_1
        // could cut off the attack/stun clip and cause animation events such as OnAttackEnd to never fire.
        if (isDead) return;
        if (combatHandler != null && (combatHandler.IsAttacking || combatHandler.IsStunned)) return;

        if (hurtRoutine != null)
            StopCoroutine(hurtRoutine);
        hurtRoutine = StartCoroutine(HurtRoutine());
    }

    private IEnumerator HurtRoutine()
    {
        isHurting = true;
        ChangeAnimation(Anim_Hurt);

        yield return HurtTransitionDelay;
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);

        isHurting = false;
        hurtRoutine = null;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnDeath += HandleDeath;
            health.OnHurt += HandleHurt;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnDeath -= HandleDeath;
            health.OnHurt -= HandleHurt;
        }
    }
}
