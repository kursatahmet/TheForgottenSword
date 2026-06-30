using UnityEngine;

/// <summary>
/// Abstract base ScriptableObject for all quest action conditions
/// (e.g. kill enemy, reach location). Concrete types receive progress via
/// UpdateProgress and evaluate completion via CheckCondition.
/// </summary>
public abstract class QuestActionSO : ScriptableObject
{
    [Header("Action State")]
    [Tooltip("Whether the action condition has been met. Reset at Play Mode entry.")]
    [SerializeField] protected bool isCompleted;

    /// <summary>
    /// Whether the action condition has been satisfied (read-only).
    /// </summary>
    public bool IsCompleted => isCompleted;

    /// <summary>
    /// Evaluates whether the action is complete and updates isCompleted accordingly.
    /// </summary>
    public abstract bool CheckCondition();

    /// <summary>
    /// Called by QuestManager.NotifyAction to deliver progress data to this action.
    /// </summary>
    /// <param name="eventId">Identifier meaningful to this action type (e.g. enemyType).</param>
    /// <param name="data">Optional additional data.</param>
    public abstract void UpdateProgress(string eventId, object data);

    /// <summary>
    /// Resets runtime state when the asset is loaded so Play Mode always starts clean.
    /// Subclasses that override this must call base.OnEnable().
    /// </summary>
    protected virtual void OnEnable()
    {
        isCompleted = false;
    }
}
