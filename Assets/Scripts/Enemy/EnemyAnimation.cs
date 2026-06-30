using System.Collections;
using UnityEngine;

public class EnemyAnimation : AnimationController
{
    [SerializeField] private EnemyHealth health;
    [SerializeField] private EnemyController controller;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private EnemyCombatHandler combatHandler;

    private bool isDead = false;
    private bool isHurting = false;

    private static readonly WaitForSeconds HurtTransitionDelay = new(0.1f);

    private static readonly int Enemy_Idle   = Animator.StringToHash("EnemyIdle");
    private static readonly int Enemy_Run    = Animator.StringToHash("EnemyRun");
    private static readonly int Enemy_Attack = Animator.StringToHash("EnemyAttack");
    private static readonly int Enemy_Hurt   = Animator.StringToHash("EnemyHurt");
    private static readonly int Enemy_Stun   = Animator.StringToHash("EnemyStun");
    private static readonly int Enemy_Death  = Animator.StringToHash("EnemyDeath");

    private void Update()
    {
        CheckAnimationState();
    }

    protected override void CheckAnimationState()
    {
        if (isDead) return;
        if (isHurting) return;

        if (controller.state == EnemyAttackState.Attacking)
        {
            // During the telegraph the attack animation (the strike) does not start yet;
            // the enemy waits in the Idle pose and shows the visual warning (color/icon).
            if (combatHandler != null && combatHandler.IsTelegraphing)
            {
                ChangeAnimation(Enemy_Idle);
                return;
            }

            ChangeAnimation(Enemy_Attack);
            return;
        }

        if (controller.state == EnemyAttackState.Stunning)
        {
            ChangeAnimation(Enemy_Stun);
            return;
        }

        if (rb != null && Mathf.Abs(rb.linearVelocity.x) > 0.1f)
            ChangeAnimation(Enemy_Run);
        else
            ChangeAnimation(Enemy_Idle);
    }

    private void EnemyHurtAnimation()
    {
        if (isDead) return;
        StartCoroutine(HurtRoutine());
    }

    private IEnumerator HurtRoutine()
    {
        isHurting = true;
        ChangeAnimation(Enemy_Hurt);

        yield return HurtTransitionDelay;
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);

        isHurting = false;
    }

    private void EnemyDieAnimation()
    {
        isDead = true;
        ChangeAnimation(Enemy_Death);
    }

    private void OnEnable()
    {
        health.OnHurt  += EnemyHurtAnimation;
        health.OnDeath += EnemyDieAnimation;
    }

    private void OnDisable()
    {
        health.OnHurt  -= EnemyHurtAnimation;
        health.OnDeath -= EnemyDieAnimation;
    }
}
