using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "InAttackRange", story: "[Player] is in [Agent] attack range", category: "Conditions", id: "dcfda76d590e60656be9342b15b18ddf")]
public partial class InAttackRangeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    private EnemyController controller;

    public override bool IsTrue()
    {
        if (Agent.Value == null || Player.Value == null) return false;

        Health health = Player.Value.GetComponent<Health>();
        if (health != null && !health.IsAlive) return false;

        // Exactly the same measurement logic as in ChasePlayerAction
        float xDiff = Player.Value.transform.position.x - Agent.Value.transform.position.x;
        float distance = Mathf.Abs(xDiff);

        controller = Agent.Value.GetComponent<EnemyController>();

        if (distance <= controller.AttackRange)
        {
            return true;
        }

        return false;
    }
}
