using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ScriptableObject quest definition. Carries the quest identity, required actions,
/// rewards, and start/completion event channels.
/// </summary>
[CreateAssetMenu(fileName = "QuestSO", menuName = "Question/Quest/Quest")]
public class QuestSO : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Unique quest identifier (used for save/load).")]
    [SerializeField] private string questId;

    [Tooltip("Display name shown in the UI.")]
    [SerializeField] private string questName;

    [Tooltip("Detailed description of the quest objective.")]
    [SerializeField, TextArea] private string description;

    [Header("Required Actions")]
    [Tooltip("ALL of these actions must be completed to finish the quest.")]
    [SerializeField] private List<QuestActionSO> requiredActions = new();

    [Header("Rewards")]
    [Tooltip("Rewards granted when the quest is completed.")]
    [SerializeField] private List<QuestRewardSO> rewards = new();

    [Header("Events")]
    [Tooltip("Event channel raised when the quest is started.")]
    [SerializeField] private GameEventSO onQuestStarted;

    [Tooltip("Event channel raised when the quest is completed.")]
    [SerializeField] private GameEventSO onQuestCompleted;

    [Header("Runtime State")]
    [Tooltip("Whether this quest has been completed. Reset at Play Mode entry.")]
    [SerializeField] private bool isCompleted;

    public string QuestId => questId;
    public string QuestName => questName;
    public string Description => description;
    public IReadOnlyList<QuestActionSO> RequiredActions => requiredActions;
    public IReadOnlyList<QuestRewardSO> Rewards => rewards;
    public GameEventSO OnQuestStarted => onQuestStarted;
    public GameEventSO OnQuestCompleted => onQuestCompleted;
    public bool IsCompleted => isCompleted;

    /// <summary>
    /// Called by QuestManager once all required actions are satisfied; permanently marks the quest complete.
    /// </summary>
    public void MarkCompleted()
    {
        isCompleted = true;
    }

    private void OnEnable()
    {
        // Reset on Play Mode entry so the quest can be retested in the editor.
        isCompleted = false;
    }
}
