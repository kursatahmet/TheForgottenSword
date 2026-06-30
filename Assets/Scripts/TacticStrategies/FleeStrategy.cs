using UnityEngine;

[CreateAssetMenu(fileName = "FleeStrategy", menuName = "TacticStrategy/Flee")]
public class FleeStrategy : BaseTacticStrategy
{
    [Tooltip("An enemy that drops below this HP ratio starts fleeing (0-1)")]
    [SerializeField, Range(0f, 1f)] private float _hpThreshold = 0.25f;

    [Tooltip("The distance to move away from the player")]
    [SerializeField] private float _fleeDistance = 20f;

    public override void OnSquadExit(SquadController squad)
    {
        SetEnemyCollision(squad, ignore: false);
    }

    public override void Execute(SquadController squad)
    {
        Transform player = squad.Player;
        if (player == null) return;

        bool anyFleeing = false;

        foreach (var member in squad.Squad)
        {
            if (!member.gameObject.activeSelf) continue;

            var health = member.Health;
            if (health == null) continue;

            float ratio = health.CurrentHealth / health.MaxHealth;

            if (ratio <= _hpThreshold)
            {
                float fleeDir = Mathf.Sign(member.transform.position.x - player.position.x);
                Vector2 fleeTarget = (Vector2)member.transform.position + new Vector2(fleeDir * _fleeDistance, 0f);
                member.SetOrder(EnemyTacticOrder.Flee, fleeTarget);
                anyFleeing = true;
            }
            else if (member.CurrentOrder == EnemyTacticOrder.Flee)
            {
                member.ClearOrder();
            }
        }

        SetEnemyCollision(squad, ignore: anyFleeing);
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
}
