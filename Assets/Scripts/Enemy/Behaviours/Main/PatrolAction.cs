using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Patrol",
    story: "[Agent] patrols between waypoints",
    category: "Enemy/Movement",
    id: "b1e2d3c4-a5f6-e7d8-c9b0-a1e2d3c4a5f6")]
public partial class PatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<bool> IsChasing;

    private EnemyController _controller;
    private Rigidbody2D _rb;
    private EnemyFacing _facing;
    private EnemyTacticHandler _tacticHandler;
    private Knockback _knockback;

    protected override Status OnStart()
    {
        if (Agent?.Value == null) return Status.Failure;

        _controller = Agent.Value.GetComponent<EnemyController>();
        _rb = Agent.Value.GetComponent<Rigidbody2D>();
        _facing = Agent.Value.GetComponent<EnemyFacing>();
        _tacticHandler = Agent.Value.GetComponent<EnemyTacticHandler>();
        _knockback = Agent.Value.GetComponent<Knockback>();

        if (_controller == null || _rb == null) return Status.Failure;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_knockback != null && _knockback.IsKnockedBack) return Status.Running;

        // If a squad tactic has been activated or someone in the squad has detected the player, leave patrol and return to the BG BranchingCondition
        if (_tacticHandler?.Squad != null && (_tacticHandler.Squad.TacticActive || _tacticHandler.Squad.PlayerSpotted))
        {
            _rb.linearVelocityX = 0f;
            if (_tacticHandler.Squad.Player != null)
                Player.Value = _tacticHandler.Squad.Player.gameObject;
            IsChasing.Value = true;
            return Status.Success;
        }

        // Player detection check every tick
        if (CheckForPlayer())
        {
            _tacticHandler?.Squad?.AlertSquad();
            _rb.linearVelocityX = 0f;
            IsChasing.Value = true;
            return Status.Success;
        }

        if (_controller.PatrolPoints == null || _controller.PatrolPoints.Length == 0)
        {
            _rb.linearVelocityX = 0f;
            return Status.Running;
        }

        Transform target = _controller.PatrolPoints[_controller.CurrentPatrolIndex];
        if (target == null) return Status.Failure;

        float xDiff = target.position.x - Agent.Value.transform.position.x;

        if (Mathf.Abs(xDiff) < 0.2f)
        {
            _controller.CurrentPatrolIndex = (_controller.CurrentPatrolIndex + 1) % _controller.PatrolPoints.Length;
            return Status.Running;
        }

        float direction = Mathf.Sign(xDiff);
        _rb.linearVelocityX = direction * _controller.PatrolSpeed;

        _facing?.SetFacing(direction < 0);

        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (_rb != null)
            _rb.linearVelocityX = 0f;
    }

    private bool CheckForPlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(
            Agent.Value.transform.position,
            _controller.DetectionRange,
            _controller.PlayerLayer
        );

        if (hit != null)
        {
            Player.Value = hit.gameObject;
            return true;
        }

        return false;
    }
}
