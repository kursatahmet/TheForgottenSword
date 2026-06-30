using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShieldWallStrategy", menuName = "TacticStrategy/ShieldWall")]
public class ShieldWallStrategy : BaseTacticStrategy
{
    [Tooltip("The distance at which the infantry stand in front of the archer")]
    [SerializeField] private float _slotOffset = 1.5f;

    public override void Execute(SquadController squad)
    {
        Transform player = squad.Player;
        if (player == null) return;

        var infantry = new List<EnemyTacticHandler>();
        var archers = new List<EnemyTacticHandler>();

        foreach (var member in squad.Squad)
        {
            if (!member.gameObject.activeSelf) continue;
            if (member.Role == EnemyRole.Infantry) infantry.Add(member);
            else if (member.Role == EnemyRole.Archer) archers.Add(member);
        }

        // Pair each archer with one infantry guard
        for (int i = 0; i < archers.Count; i++)
        {
            if (i >= infantry.Count) break;

            var inf = infantry[i];
            if (IsInAttackRange(inf, player))
            {
                inf.ClearOrder();
                continue;
            }

            Vector2 archerPos = archers[i].transform.position;
            float dirToPlayer = Mathf.Sign(player.position.x - archerPos.x);
            Vector2 slot = archerPos + new Vector2(dirToPlayer * _slotOffset, 0f);

            inf.SetOrder(EnemyTacticOrder.MoveToSlot, slot);
        }

        // Unpaired infantry also take position
        for (int i = archers.Count; i < infantry.Count; i++)
        {
            var inf = infantry[i];
            if (IsInAttackRange(inf, player))
                inf.ClearOrder();
            else
                inf.SetOrder(EnemyTacticOrder.HoldPosition);
        }

        // Archers stay in place; they can attack if in range
        foreach (var archer in archers)
        {
            if (IsInAttackRange(archer, player))
                archer.ClearOrder();
            else
                archer.SetOrder(EnemyTacticOrder.HoldPosition);
        }
    }

    private bool IsInAttackRange(EnemyTacticHandler member, Transform player)
    {
        if (member.Controller == null) return false;
        float dist = Mathf.Abs(player.position.x - member.transform.position.x);
        return dist <= member.Controller.AttackRange;
    }
}
