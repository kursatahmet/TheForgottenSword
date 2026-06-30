using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsSquadTacticActiveCondition", story: "[Agent] squad tactic is active", category: "Conditions", id: "5f79d5f4cdf6bb4e948c6f108e03db02")]
public partial class IsSquadTacticActiveCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;

    public override bool IsTrue()
    {
        if (Agent?.Value == null) return false;

        var handler = Agent.Value.GetComponent<EnemyTacticHandler>();
        return handler?.Squad != null && handler.Squad.TacticActive;
    }
}
