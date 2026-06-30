using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Enemy/BossAttacking", story: "[Agent] attacks [Player] with combo", category: "Action", id: "e15a369457db4761be016ccb7111dbb8")]
public partial class BossAttackingAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<bool> IsChasing;

    private EnemyController controller;
    private BossCombatHandler combatHandler;
    private BossComboHandler comboHandler;
    private bool hasActed;

    protected override Status OnStart()
    {
        if (Agent.Value == null) return Status.Failure;

        if (controller == null)
            controller = Agent.Value.GetComponent<EnemyController>();
        if (combatHandler == null)
            combatHandler = Agent.Value.GetComponent<BossCombatHandler>();
        if (comboHandler == null)
            comboHandler = Agent.Value.GetComponent<BossComboHandler>();

        hasActed = false;

        if (Player?.Value == null || !IsPlayerAlive())
        {
            IsChasing.Value = false;
            return Status.Failure;
        }

        if (combatHandler != null && combatHandler.IsStunned)
        {
            controller.state = EnemyAttackState.Stunning;
            return Status.Running;
        }

        if (combatHandler != null && comboHandler != null)
        {
            AttackType nextAttack = comboHandler.GetNextAttack();
            combatHandler.StartAttack(nextAttack);
        }

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (combatHandler == null) return Status.Failure;

        if (combatHandler.IsStunned)
        {
            controller.state = EnemyAttackState.Stunning;
            hasActed = true;
            return Status.Running;
        }

        if (combatHandler.IsAttacking)
        {
            controller.state = EnemyAttackState.Attacking;
            hasActed = true;
            return Status.Running;
        }

        if (!hasActed)
        {
            hasActed = true;
            return Status.Running;
        }

        // The attack is over — is the player still within detection range?
        controller.state = EnemyAttackState.Idle;

        if (Player?.Value == null || !IsPlayerAlive())
        {
            IsChasing.Value = false;
            return Status.Success;
        }

        float distance = Mathf.Abs(Player.Value.transform.position.x - Agent.Value.transform.position.x);
        if (distance > controller.DetectionRange)
            IsChasing.Value = false;

        return Status.Success;
    }

    protected override void OnEnd()
    {
        if (controller != null && combatHandler != null && !combatHandler.IsStunned)
            controller.state = EnemyAttackState.Idle;
    }

    private bool IsPlayerAlive()
    {
        Health health = Player.Value.GetComponent<Health>();
        return health == null || health.IsAlive;
    }
}
