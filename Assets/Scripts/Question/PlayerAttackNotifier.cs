using UnityEngine;

[RequireComponent(typeof(PlayerCombatHandler))]
public class PlayerAttackNotifier : MonoBehaviour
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

        string actionId = combatHandler.CurrentAttack switch
        {
            AttackType.Light => "LightAttack",
            AttackType.Heavy => "HeavyAttack",
            AttackType.AoE   => "ZoneAttack",
            _                => null
        };

        if (actionId != null)
            QuestManager.Instance.NotifyAction(actionId);
    }
}
