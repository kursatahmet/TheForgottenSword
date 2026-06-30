using UnityEngine;

[CreateAssetMenu(fileName = "FeignedRetreatStrategy", menuName = "TacticStrategy/FeignedRetreat")]
public class FeignedRetreatStrategy : BaseTacticStrategy
{
    // Configuration — stored in the SO, no runtime state is kept
    [Tooltip("Feigned retreat speed multiplier (multiplied with EnemyController.ChaseSpeed)")]
    [SerializeField] private float _retreatSpeedMultiplier = 0.8f;

    public override void OnSquadEnter(SquadController squad)
    {
        squad.AmbushTriggered = false;
        squad.Phase = 0;
        SetEnemyCollision(squad, ignore: true);
    }

    public override void OnSquadExit(SquadController squad)
    {
        SetEnemyCollision(squad, ignore: false);
    }

    public override void Execute(SquadController squad)
    {
        if (squad.AmbushTriggered) return;

        Transform player = squad.Player;
        if (player == null || squad.BaitPoint == null) return;

        float distToTrap = Vector2.Distance(player.position, squad.BaitPoint.position);
        if (distToTrap <= squad.AmbushTriggerRadius)
        {
            squad.AmbushTriggered = true;
            squad.ClearAllOrders();
            SetEnemyCollision(squad, ignore: false);
            return;
        }

        foreach (var member in squad.Squad)
        {
            if (!member.gameObject.activeSelf) continue;
            if (member.Role != EnemyRole.Infantry) continue;

            member.SetOrder(EnemyTacticOrder.Bait, squad.BaitPoint.position);
        }
    }

    private void SetEnemyCollision(SquadController squad, bool ignore)
    {
        int layer = -1;
        foreach (var member in squad.Squad)
        {
            if (member.gameObject.activeSelf)
            {
                layer = member.gameObject.layer;
                break;
            }
        }

        if (layer >= 0)
            Physics2D.IgnoreLayerCollision(layer, layer, ignore);
    }

    public float RetreatSpeedMultiplier => _retreatSpeedMultiplier;
}
