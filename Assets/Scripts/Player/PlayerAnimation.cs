using UnityEngine;
using System.Collections;
using Reflex.Attributes;

public class PlayerAnimation : AnimationController
{
    [Inject] private PlayerMovement movement;
    [Inject] private PlayerHealth health;
    [SerializeField] private PlayerCombatHandler combatHandler; 

    private bool isDead = false;
    private bool isHurting = false;

    private void Update()
    {
        CheckAnimationState();
    }

    private static readonly int Player_Idle = Animator.StringToHash("Idle");
    private static readonly int Player_Walk = Animator.StringToHash("Walk");
    private static readonly int Player_Jump = Animator.StringToHash("Jump");
    
    private static readonly int Player_Light_Attack = Animator.StringToHash("LightAttack");
    private static readonly int Player_Heavy_Attack = Animator.StringToHash("HeavyAttack");
    private static readonly int Player_Zone_Attack = Animator.StringToHash("ZoneAttack");

    private static readonly int Player_Hurt = Animator.StringToHash("Hurt");
    private static readonly int Player_Death = Animator.StringToHash("Death");

    protected override void CheckAnimationState()
    {
        if (isDead) return;

        if (isHurting) return;

        if (combatHandler != null && combatHandler.IsAttacking)
        {
            switch (combatHandler.CurrentAttack)
            {
                case AttackType.Light:
                    ChangeAnimation(Player_Light_Attack);
                    return;
                case AttackType.Heavy:
                    ChangeAnimation(Player_Heavy_Attack);
                    return;
                case AttackType.AoE:
                    ChangeAnimation(Player_Zone_Attack);
                    return;
            }
        }

        if (movement.IsDodging)
        {
            ChangeAnimation(Player_Idle);
            return;
        }

        if (!movement.IsGround())
        {
            ChangeAnimation(Player_Jump);
            return;
        }

        if (movement.Horizontal != 0)
        {
            ChangeAnimation(Player_Walk);
        }
        else
        {
            ChangeAnimation(Player_Idle);
        }
    }

    private void PlayerHurtAnimation()
    {
        if (isDead) return;

        // If we were hit during an attack, cancel the attack. Otherwise, because the Hurt animation
        // interrupts the attack clip, the OnAttackEnd event never fires, IsAttacking stays true
        // and the attack animation replays once Hurt ends.
        if (combatHandler != null) combatHandler.CancelAttack();

        StartCoroutine(HurtRoutine());
    }

    private IEnumerator HurtRoutine()
    {
        isHurting = true;
        ChangeAnimation(Player_Hurt);
        Debug.Log("Player HURT!");

        // Wait for transition to happen
        yield return new WaitForSeconds(0.1f);

        // Wait until animation finishes
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.0f);

        isHurting = false;
    }

    private void PlayerDieAnimation()
    {
        isDead = true;
        ChangeAnimation(Player_Death);
        Debug.Log("Player DEATH!");
    }

    private void OnEnable()
    {
        health.Hurting += PlayerHurtAnimation;
        health.Dying += PlayerDieAnimation;
    }

    private void OnDisable()
    {
        health.Hurting -= PlayerHurtAnimation;
        health.Dying -= PlayerDieAnimation;
    }
}