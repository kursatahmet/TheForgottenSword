using UnityEngine;

[RequireComponent(typeof(PlayerCombatHandler))]
public class CombatResultNotifier : MonoBehaviour
{
    private PlayerCombatHandler combatHandler;

    private void Awake()
    {
        combatHandler = GetComponent<PlayerCombatHandler>();
    }

    private void OnEnable()
    {
        combatHandler.OnAttackResolved += HandleAttackResolved;
    }

    private void OnDisable()
    {
        combatHandler.OnAttackResolved -= HandleAttackResolved;
    }

    private void HandleAttackResolved(CombatResult result)
    {
        if (QuestManager.Instance == null) return;

        string actionId = result switch
        {
            CombatResult.Parry         => "Parry",
            CombatResult.CounterAttack => "CounterAttack",
            _                          => null
        };

        if (actionId != null)
            QuestManager.Instance.NotifyAction(actionId);
    }
}
