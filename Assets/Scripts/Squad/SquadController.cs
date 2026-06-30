using System.Collections.Generic;
using UnityEngine;

public class SquadController : MonoBehaviour
{
    [Header("Squad Members")]
    [SerializeField] private List<EnemyTacticHandler> _squad = new();

    [Header("Player Reference")]
    [SerializeField] private Transform _player;

    [Header("Active Tactic")]
    [SerializeField] private BaseTacticStrategy _currentTactic;

    [Header("Feigned Retreat Settings")]
    public Transform BaitPoint;
    public float AmbushTriggerRadius = 5f;

    // Runtime state — ScriptableObject'te tutulmaz, burada tutulur
    public bool AmbushTriggered { get; set; }
    public int Phase { get; set; }
    public bool TacticActive { get; private set; }
    public bool PlayerSpotted { get; private set; }

    public IReadOnlyList<EnemyTacticHandler> Squad => _squad;
    public Transform Player => _player;

    public void ActivateTactic()
    {
        TacticActive = true;
    }

    public void AlertSquad()
    {
        PlayerSpotted = true;
    }

    private void Start()
    {
        foreach (var member in _squad)
            member.SetSquad(this);
    }

    private void Update()
    {
        if (_currentTactic != null)
            _currentTactic.Execute(this);
    }

    public void SetTactic(BaseTacticStrategy newTactic)
    {
        _currentTactic?.OnSquadExit(this);
        _currentTactic = newTactic;
        _currentTactic?.OnSquadEnter(this);
    }

    public void ClearAllOrders()
    {
        foreach (var member in _squad)
            member.ClearOrder();
    }

    private void OnDrawGizmosSelected()
    {
        if (BaitPoint == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(BaitPoint.position, AmbushTriggerRadius);
    }
}
