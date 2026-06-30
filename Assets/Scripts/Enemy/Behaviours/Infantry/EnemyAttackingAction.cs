using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Enemy/EnemyAttacking", story: "[Agent] attacks [Player]", category: "Action", id: "425ded56ad675a900f313ffa78d7deb2")]
public partial class EnemyAttackingAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<bool> IsChasing;

    private EnemyController controller;
    private EnemyCombatHandler combatHandler;
    private bool hasActed;

    protected override Status OnStart()
    {
        if (Agent.Value == null) return Status.Failure;

        if (controller == null)
            controller = Agent.Value.GetComponent<EnemyController>();
        if (combatHandler == null)
            combatHandler = Agent.Value.GetComponent<EnemyCombatHandler>();

        hasActed = false;

        // ROOT CAUSE FIX (same as Chase): if it is a squad member, always get the player from the squad —
        // the blackboard Player may be stuck at the prefab default (currentHealth=0 -> IsAlive=false).
        var tacticHandler = Agent.Value.GetComponent<EnemyTacticHandler>();
        if (tacticHandler != null && tacticHandler.Squad != null && tacticHandler.Squad.Player != null)
            Player.Value = tacticHandler.Squad.Player.gameObject;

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

        if (combatHandler != null)
            combatHandler.StartNormalAttack();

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

        if (combatHandler.IsTelegraphing || combatHandler.IsAttacking)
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

        // 2D distance + chase give-up range (hysteresis) — same threshold as Chase
        float distance = Vector2.Distance(Player.Value.transform.position, Agent.Value.transform.position);
        if (distance > controller.ChaseGiveUpRange)
            IsChasing.Value = false;

        return Status.Success;
    }

    protected override void OnEnd()
    {
        if (controller != null && !combatHandler.IsStunned)
            controller.state = EnemyAttackState.Idle;
    }

    private bool IsPlayerAlive()
    {
        Health health = Player.Value.GetComponent<Health>();
        return health == null || health.IsAlive;
    }
}
