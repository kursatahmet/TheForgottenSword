using UnityEngine;

[CreateAssetMenu(fileName = "PerformAttackActionSO", menuName = "Question/Actions/Perform Attack")]
public class PerformAttackActionSO : QuestActionSO
{
    [Header("Target Attack")]
    [Tooltip("Attack action identifier: 'LightAttack', 'HeavyAttack' or 'ZoneAttack'")]
    [SerializeField] private string attackActionId;

    public string AttackActionId => attackActionId;

    public override bool CheckCondition() => isCompleted;

    public override void UpdateProgress(string eventId, object data)
    {
        if (isCompleted) return;
        if (eventId != attackActionId) return;

        isCompleted = true;
    }
}
