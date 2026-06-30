using UnityEngine;

public class EnemyTacticHandler : MonoBehaviour
{
    [Header("Squad Role")]
    public EnemyRole Role = EnemyRole.Infantry;

    public EnemyController Controller { get; private set; }
    public Health Health { get; private set; }
    public SquadController Squad { get; private set; }
    public EnemyTacticOrder CurrentOrder { get; private set; } = EnemyTacticOrder.None;
    public Vector2 TargetPosition { get; private set; }

    private void Awake()
    {
        Controller = GetComponent<EnemyController>();
        Health = GetComponent<Health>();
    }

    public void SetSquad(SquadController squad)
    {
        Squad = squad;
    }

    public void SetOrder(EnemyTacticOrder order, Vector2 targetPosition = default)
    {
        CurrentOrder = order;
        TargetPosition = targetPosition;
    }

    public void ClearOrder()
    {
        CurrentOrder = EnemyTacticOrder.None;
        TargetPosition = default;
    }
}
