using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BlockingStrategy", menuName = "TacticStrategy/Blocking")]
public class BlockingStrategy : BaseTacticStrategy
{
    [Tooltip("The gap between infantry standing side by side")]
    [SerializeField] private float _spacing = 0.6f;

    public override void Execute(SquadController squad)
    {
        Transform player = squad.Player;
        if (player == null) return;

        var infantry = new List<EnemyTacticHandler>();
        foreach (var member in squad.Squad)
        {
            // A dead but not-yet-deactivated infantry (a corpse during the 2s DeathDelay) MUST NOT
            // OCCUPY a formation slot. Otherwise the dead front infantry is still counted as
            // "nearest/index 0" and holds the ClearOrder slot; the living infantry behind it lines up
            // behind the corpse at index 1 via MoveToSlot and stays there, unable to advance (into attack
            // range). Health.IsAlive becomes false at the moment of death (before deactivation).
            if (member.gameObject.activeSelf && member.Role == EnemyRole.Infantry
                && (member.Health == null || member.Health.IsAlive))
                infantry.Add(member);
        }

        if (infantry.Count == 0) return;

        // Let the nearest enemy come to the front — sort by distance so the queue order is not disrupted
        infantry.Sort((a, b) =>
            Mathf.Abs(a.transform.position.x - player.position.x)
            .CompareTo(Mathf.Abs(b.transform.position.x - player.position.x)));

        // Enemies cannot pass through the player (solid collider); so they are not forced to the
        // opposite side — each infantry stays on its current side. If the infantry are already split
        // across both sides (e.g. spawn formation) this naturally turns into a two-flank attack.
        var rightSide = new List<EnemyTacticHandler>();
        var leftSide = new List<EnemyTacticHandler>();
        foreach (var enemy in infantry)
        {
            if (enemy.transform.position.x >= player.position.x) rightSide.Add(enemy);
            else leftSide.Add(enemy);
        }

        ProcessSide(rightSide, player, 1f);
        ProcessSide(leftSide, player, -1f);
    }

    // dirSign: which direction this side is relative to the player (+1 right, -1 left)
    private void ProcessSide(List<EnemyTacticHandler> side, Transform player, float dirSign)
    {
        for (int i = 0; i < side.Count; i++)
        {
            var enemy = side[i];
            var controller = enemy.Controller;
            if (controller == null) continue;

            // The frontmost enemy on this side is ALWAYS left to its own AI (ClearOrder).
            // Chase in the behavior graph already brings it toward the player, and Attack attacks.
            // Giving it a forward MoveToSlot order (old behavior: an AttackRange-0.25 slot while out of
            // range) clashed with the attack logic: when the player was at the range boundary the order
            // oscillated between None<->MoveToSlot, returning the subgraph to TacticMovement every tick,
            // so Chase could not reach OnUpdate and never returned Success, meaning the attack never
            // started (the real cause of the second infantry's "approaching but standing still" issue).
            if (i == 0)
            {
                enemy.ClearOrder();
                continue;
            }

            // The ones behind (i>0) line up behind the previous one at StopDistance + i*spacing, and cannot attack.
            float slotDist = controller.StopDistance + i * _spacing;
            float targetX = player.position.x + dirSign * slotDist;
            Vector2 slot = new Vector2(targetX, enemy.transform.position.y);

            enemy.SetOrder(EnemyTacticOrder.MoveToSlot, slot);
        }
    }
}
