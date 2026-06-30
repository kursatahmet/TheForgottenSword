using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Chase Player",
    story: "[Agent] chases [Player]",
    category: "Enemy/Movement",
    id: "d3a4b5c6-d7e8-f9a0-b1c2-d3e4f5a6b7c8")]
public partial class ChasePlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<bool> IsChasing;

    private EnemyController _controller;
    private Rigidbody2D _rb;
    private EnemyFacing _facing;
    private Knockback _knockback;
    private EnemyTacticHandler _tacticHandler;

    protected override Status OnStart()
    {
        if (Agent?.Value == null) return Status.Failure;

        _controller = Agent.Value.GetComponent<EnemyController>();
        _rb = Agent.Value.GetComponent<Rigidbody2D>();
        _facing = Agent.Value.GetComponent<EnemyFacing>();
        _knockback = Agent.Value.GetComponent<Knockback>();
        _tacticHandler = Agent.Value.GetComponent<EnemyTacticHandler>();

        if (_controller == null || _rb == null) return Status.Failure;

        // If it is a squad member, always get the player from the squad: if this unit skipped Patrol and
        // entered combat directly via a tactic (through SquadTacticActive), the blackboard Player variable
        // may never have been set and may be stuck at the prefab default (currentHealth=0 -> IsAlive=false);
        // in that case Chase would think the player is "dead" and never start attacking.
        if (_tacticHandler != null && _tacticHandler.Squad != null && _tacticHandler.Squad.Player != null)
            Player.Value = _tacticHandler.Squad.Player.gameObject;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_knockback != null && _knockback.IsKnockedBack) return Status.Running;

        if (Player?.Value == null || !IsPlayerAlive())
        {
            _rb.linearVelocityX = 0f;
            IsChasing.Value = false;
            return Status.Failure;
        }

        float xDiff = Player.Value.transform.position.x - Agent.Value.transform.position.x;
        // 2D distance — circular detection radius (for the chase give-up check)
        float distance = Vector2.Distance(Player.Value.transform.position, Agent.Value.transform.position);

        _facing?.SetFacing(xDiff < 0);

        bool squadAlerted = _tacticHandler?.Squad != null && (_tacticHandler.Squad.TacticActive || _tacticHandler.Squad.PlayerSpotted);

        // If the player has left the chase give-up range, stop chasing (hysteresis — prevents oscillation
        // at the detection boundary). If the squad is alerted, this limit is disabled for individual members.
        if (!squadAlerted && distance > _controller.ChaseGiveUpRange)
        {
            _rb.linearVelocityX = 0f;
            IsChasing.Value = false;
            return Status.Failure;
        }

        // If it entered attack range, stop and move to the next action (attack).
        // Horizontal (|x|) distance is used — to stay consistent with the slot/ClearOrder logic of
        // InAttackRangeCondition and BlockingStrategy (so that the 2D distance over a player-enemy Y gap
        // does not exceed AttackRange and block the attack).
        if (Mathf.Abs(xDiff) <= _controller.AttackRange)
        {
            _rb.linearVelocityX = 0f;
            return Status.Success;
        }

        _rb.linearVelocityX = Mathf.Sign(xDiff) * _controller.ChaseSpeed;
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (_rb != null)
            _rb.linearVelocityX = 0f;
    }

    private bool IsPlayerAlive()
    {
        Health health = Player.Value.GetComponent<Health>();
        return health == null || health.IsAlive;
    }
}
