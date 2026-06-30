using UnityEngine;

/// <summary>
/// Quest action that tracks killing a required number of enemies of a specific type.
/// Progress is advanced by calling QuestManager.NotifyAction("EnemyTypeId").
/// </summary>
[CreateAssetMenu(fileName = "KillEnemyActionSO", menuName = "Question/Actions/Kill Enemy")]
public class KillEnemyActionSO : QuestActionSO
{
    [Header("Target Enemy")]
    [Tooltip("Enemy type identifier to track. Must match the string passed to NotifyAction.")]
    [SerializeField] private string enemyType;

    [Tooltip("Number of kills required to complete this action.")]
    [SerializeField] private int requiredKills = 1;

    [Tooltip("Current kill count. Reset at Play Mode entry.")]
    [SerializeField] private int currentKills;

    public string EnemyType => enemyType;
    public int RequiredKills => requiredKills;
    public int CurrentKills => currentKills;

    public override bool CheckCondition()
    {
        isCompleted = currentKills >= requiredKills;
        return isCompleted;
    }

    public override void UpdateProgress(string eventId, object data)
    {
        if (string.IsNullOrEmpty(eventId)) return;
        if (eventId != enemyType) return;
        if (isCompleted) return;

        currentKills++;
        CheckCondition();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        currentKills = 0;
    }
}
