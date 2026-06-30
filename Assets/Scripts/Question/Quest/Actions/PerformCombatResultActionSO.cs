using UnityEngine;

[CreateAssetMenu(fileName = "PerformCombatResultActionSO", menuName = "Question/Actions/Perform Combat Result")]
public class PerformCombatResultActionSO : QuestActionSO
{
    [Header("Target Result")]
    [Tooltip("Combat result identifier: 'Parry' or 'CounterAttack'")]
    [SerializeField] private string resultActionId;

    public string ResultActionId => resultActionId;

    public override bool CheckCondition() => isCompleted;

    public override void UpdateProgress(string eventId, object data)
    {
        if (isCompleted) return;
        if (eventId != resultActionId) return;

        isCompleted = true;
    }
}
