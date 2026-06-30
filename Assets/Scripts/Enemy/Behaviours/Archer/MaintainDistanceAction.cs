using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Maintain Distance",
    story: "[Agent] keeps distance from [Player]",
    category: "Enemy/Movement",
    id: "a1b2c3d4-e5f6-a7b8-c9d0-e1f2a3b4c5d6")]
public partial class MaintainDistanceAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<bool> IsChasing;

    private EnemyController _controller;
    private Rigidbody2D _rb;
    private EnemyFacing _facing;
    private Knockback _knockback;
    private EnemyTacticHandler _tacticHandler;

    private bool _wasRetreating;
    private const float BlockedVelocityEpsilon = 0.05f;

    protected override Status OnStart()
    {
        if (Agent?.Value == null) return Status.Failure;

        _controller = Agent.Value.GetComponent<EnemyController>();
        _rb = Agent.Value.GetComponent<Rigidbody2D>();
        _facing = Agent.Value.GetComponent<EnemyFacing>();
        _knockback = Agent.Value.GetComponent<Knockback>();
        _tacticHandler = Agent.Value.GetComponent<EnemyTacticHandler>();

        if (_controller == null || _rb == null) return Status.Failure;

        _wasRetreating = false;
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
        float distance = Mathf.Abs(xDiff);

        _facing?.SetFacing(xDiff < 0);

        bool squadAlerted = _tacticHandler?.Squad != null && (_tacticHandler.Squad.TacticActive || _tacticHandler.Squad.PlayerSpotted);

        // If the player has left the detection area, stop chasing.
        // If the squad is alerted (another member has already detected the player) this limit is disabled —
        // otherwise the archer would never approach a player outside its own DetectionRange.
        if (!squadAlerted && distance > _controller.DetectionRange)
        {
            _rb.linearVelocityX = 0f;
            IsChasing.Value = false;
            return Status.Failure;
        }

        // Player too close — retreat
        if (distance < _controller.StopDistance)
        {
            // A retreat velocity was assigned in the previous frame; if the physics engine has
            // damped that velocity due to a wall/boundary collision (the real velocity is still ~0),
            // the archer is stuck — switch to attacking without waiting.
            if (_wasRetreating && Mathf.Abs(_rb.linearVelocityX) < BlockedVelocityEpsilon)
            {
                _wasRetreating = false;
                _rb.linearVelocityX = 0f;
                return Status.Success;
            }

            float retreatDir = -Mathf.Sign(xDiff);
            _rb.linearVelocityX = retreatDir * _controller.ChaseSpeed;
            _wasRetreating = true;
            return Status.Running;
        }

        _wasRetreating = false;

        // Player within firing range — stop and fire (Success → move to attack node)
        if (distance <= _controller.AttackRange)
        {
            _rb.linearVelocityX = 0f;
            return Status.Success;
        }

        // Player far away but within detection range — approach
        float chaseDir = Mathf.Sign(xDiff);
        _rb.linearVelocityX = chaseDir * _controller.ChaseSpeed;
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
