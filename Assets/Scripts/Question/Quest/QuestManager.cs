using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central orchestrator of the quest system. Maintains active quests, distributes
/// action notifications from external systems to the relevant QuestActionSOs, and
/// applies rewards when a quest is completed. Operates as a lazy, thread-safe Singleton
/// that persists across scene loads via DontDestroyOnLoad.
///
/// Architectural constraints:
///  - GetComponent is never called here; the player reference is supplied externally via SetPlayer.
///  - No direct references to concrete systems such as InventorySystem or SkillSystem;
///    all cross-system communication goes through QuestActionSO, QuestRewardSO, and GameEventSO.
/// </summary>
public class QuestManager : MonoBehaviour
{
    private static QuestManager instance;
    private static readonly object lockObject = new();
    private static bool applicationQuitting;

    /// <summary>
    /// Singleton accessor. Creates a new instance automatically if none exists in the scene.
    /// </summary>
    public static QuestManager Instance
    {
        get
        {
            if (applicationQuitting) return null;
            if (instance != null) return instance;

            lock (lockObject)
            {
                if (instance != null) return instance;

                instance = FindFirstObjectByType<QuestManager>();
                if (instance != null) return instance;

                var go = new GameObject(nameof(QuestManager));
                instance = go.AddComponent<QuestManager>();
                return instance;
            }
        }
    }

    [Header("Active Quests")]
    [Tooltip("Quests currently being tracked. Added via StartQuest; removed automatically on completion.")]
    [SerializeField] private List<QuestSO> activeQuests = new();

    [Header("Player Reference")]
    [Tooltip("Player GameObject passed to Reward.Grant calls. Must be assigned via SetPlayer.")]
    [SerializeField] private GameObject player;

    private readonly HashSet<QuestSO> completedQuests = new();

    private void Awake()
    {
        lock (lockObject)
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }
        DontDestroyOnLoad(gameObject);
    }

    private void OnApplicationQuit()
    {
        applicationQuitting = true;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    /// <summary>
    /// Assigns the player GameObject used in Reward.Grant calls.
    /// QuestManager never locates the player itself; this preserves loose coupling.
    /// </summary>
    public void SetPlayer(GameObject playerObject)
    {
        player = playerObject;
    }

    /// <summary>
    /// Adds the given quest to the active list and raises its onQuestStarted event.
    /// Quests that are already active or have been completed are silently ignored.
    /// </summary>
    public void StartQuest(QuestSO quest)
    {
        if (quest == null)
        {
            Debug.LogWarning($"[{nameof(QuestManager)}] Cannot start a null quest.");
            return;
        }
        if (completedQuests.Contains(quest))
        {
            Debug.LogWarning($"[{nameof(QuestManager)}] Quest '{quest.QuestId}' is already completed.");
            return;
        }
        if (activeQuests.Contains(quest))
        {
            Debug.LogWarning($"[{nameof(QuestManager)}] Quest '{quest.QuestId}' is already active.");
            return;
        }

        activeQuests.Add(quest);
        if (quest.OnQuestStarted != null)
            quest.OnQuestStarted.Raise(quest);
    }

    /// <summary>
    /// Called by external systems (combat, triggers, etc.) to report that an action has occurred.
    /// Forwards UpdateProgress to all actions on every active quest, then checks for completion.
    /// </summary>
    /// <param name="actionId">Identifier filtered by each QuestActionSO (e.g. enemyType).</param>
    /// <param name="data">Optional additional data.</param>
    public void NotifyAction(string actionId, object data = null)
    {
        if (string.IsNullOrEmpty(actionId))
        {
            Debug.LogWarning($"[{nameof(QuestManager)}] NotifyAction called with an empty actionId.");
            return;
        }

        // Iterate backwards because CheckQuestCompletion may remove entries from the list.
        for (int i = activeQuests.Count - 1; i >= 0; i--)
        {
            var quest = activeQuests[i];
            if (quest == null)
            {
                activeQuests.RemoveAt(i);
                continue;
            }

            bool anyProgressed = false;
            foreach (var action in quest.RequiredActions)
            {
                if (action == null) continue;
                action.UpdateProgress(actionId, data);
                anyProgressed = true;
            }

            if (anyProgressed)
                CheckQuestCompletion(quest);
        }
    }

    /// <summary>
    /// Checks whether all required actions on the given quest are satisfied.
    /// If so, grants rewards, raises onQuestCompleted, and moves the quest to the completed set.
    /// </summary>
    private void CheckQuestCompletion(QuestSO quest)
    {
        if (quest == null) return;
        if (quest.IsCompleted) return;

        foreach (var action in quest.RequiredActions)
        {
            if (action == null) continue;
            if (!action.CheckCondition()) return;
        }

        // All actions satisfied — grant rewards and close the quest.
        quest.MarkCompleted();
        completedQuests.Add(quest);
        activeQuests.Remove(quest);

        foreach (var reward in quest.Rewards)
        {
            if (reward == null) continue;
            reward.Grant(player);
        }

        if (quest.OnQuestCompleted != null)
            quest.OnQuestCompleted.Raise(quest);
    }
}
