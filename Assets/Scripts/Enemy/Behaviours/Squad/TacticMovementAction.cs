using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Tactic Movement",
    story: "[Agent] executes tactic order",
    category: "Enemy/Tactics",
    id: "a1b2c3d4-e5f6-7890-abcd-ef1234567890")]
public partial class TacticMovementAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    private EnemyController _controller;
    private EnemyTacticHandler _tacticHandler;
    private Rigidbody2D _rb;
    private EnemyFacing _facing;
    private Knockback _knockback;

    protected override Status OnStart()
    {
        if (Agent?.Value == null) return Status.Failure;

        _controller = Agent.Value.GetComponent<EnemyController>();
        _tacticHandler = Agent.Value.GetComponent<EnemyTacticHandler>();
        _rb = Agent.Value.GetComponent<Rigidbody2D>();
        _facing = Agent.Value.GetComponent<EnemyFacing>();
        _knockback = Agent.Value.GetComponent<Knockback>();

        if (_tacticHandler == null || _rb == null) return Status.Failure;

        // If there is no active order, return Success — the Sequence moves to the next node (Chase/Attack)
        if (_tacticHandler.CurrentOrder == EnemyTacticOrder.None)
            return Status.Success;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_tacticHandler == null) return Status.Failure;
        if (_knockback != null && _knockback.IsKnockedBack) return Status.Running;

        switch (_tacticHandler.CurrentOrder)
        {
            case EnemyTacticOrder.None:
                _rb.linearVelocityX = 0f;
                return Status.Success;

            case EnemyTacticOrder.HoldPosition:
                _rb.linearVelocityX = 0f;
                return Status.Running;

            case EnemyTacticOrder.MoveToSlot:
                return MoveToward(_tacticHandler.TargetPosition, _controller.ChaseSpeed);

            case EnemyTacticOrder.Bait:
                float retreatSpeed = _controller != null ? _controller.ChaseSpeed * 0.8f : 2f;
                return MoveToward(_tacticHandler.TargetPosition, retreatSpeed);

            case EnemyTacticOrder.Flee:
                return MoveToward(_tacticHandler.TargetPosition, _controller.ChaseSpeed * 1.2f);

            default:
                return Status.Success;
        }
    }

    protected override void OnEnd()
    {
        if (_rb != null)
            _rb.linearVelocityX = 0f;
    }

    private Status MoveToward(Vector2 target, float speed)
    {
        float xDiff = target.x - Agent.Value.transform.position.x;

        _facing?.SetFacing(xDiff < 0);

        if (Mathf.Abs(xDiff) <= 0.2f)
        {
            _rb.linearVelocityX = 0f;
            return Status.Running;
        }

        _rb.linearVelocityX = Mathf.Sign(xDiff) * speed;
        return Status.Running;
    }
}
