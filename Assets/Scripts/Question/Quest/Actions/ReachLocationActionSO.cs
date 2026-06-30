using UnityEngine;

/// <summary>
/// Quest action that tracks whether the player has reached a specific location.
/// A system such as a trigger collider must call
/// QuestManager.NotifyAction("locationId") when the player arrives.
/// </summary>
[CreateAssetMenu(fileName = "ReachLocationActionSO", menuName = "Question/Actions/Reach Location")]
public class ReachLocationActionSO : QuestActionSO
{
    [Header("Target Location")]
    [Tooltip("Location identifier to track. Must match the string passed to NotifyAction.")]
    [SerializeField] private string locationId;

    [Tooltip("Whether the location has been reached. Reset at Play Mode entry.")]
    [SerializeField] private bool isReached;

    public string LocationId => locationId;
    public bool IsReached => isReached;

    public override bool CheckCondition()
    {
        isCompleted = isReached;
        return isCompleted;
    }

    public override void UpdateProgress(string eventId, object data)
    {
        if (string.IsNullOrEmpty(eventId)) return;
        if (eventId != locationId) return;
        if (isCompleted) return;

        isReached = true;
        CheckCondition();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        isReached = false;
    }
}
