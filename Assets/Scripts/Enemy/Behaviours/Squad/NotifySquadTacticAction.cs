using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "Notify Squad Tactic",
    story: "[Agent] notifies squad to activate tactic",
    category: "Enemy/Tactics",
    id: "b2c3d4e5-f6a7-8901-bcde-f12345678901")]
public partial class NotifySquadTacticAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    protected override Status OnStart()
    {
        if (Agent?.Value == null) return Status.Failure;

        var handler = Agent.Value.GetComponent<EnemyTacticHandler>();
        handler?.Squad?.ActivateTactic();

        return Status.Success;
    }
}
