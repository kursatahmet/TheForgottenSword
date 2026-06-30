using UnityEngine;

/// <summary>
/// Sends a location notification to QuestManager when the player enters the trigger area.
/// Requires a Collider2D set to Is Trigger.
/// The locationId must match ReachLocationActionSO.locationId exactly.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LocationTrigger : MonoBehaviour
{
    [Header("Quest Notification")]
    [Tooltip("Location identifier that must match ReachLocationActionSO.locationId exactly (e.g. 'dungeon_entrance').")]
    [SerializeField] private string locationId;

    [Tooltip("Only objects with this tag will activate the trigger (typically 'Player').")]
    [SerializeField] private string playerTag = "Player";

    [Tooltip("When true the notification is sent only once; re-entering the area has no effect.")]
    [SerializeField] private bool triggerOnce = true;

    private bool triggered;

    private void Awake()
    {
        var col = GetComponent<Collider2D>();
        if (!col.isTrigger)
            Debug.LogWarning($"[{name}] LocationTrigger: the Collider2D must have 'Is Trigger' enabled.");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && triggered) return;
        if (!other.CompareTag(playerTag)) return;
        if (string.IsNullOrEmpty(locationId))
        {
            Debug.LogWarning($"[{name}] LocationTrigger has no locationId assigned.");
            return;
        }
        if (QuestManager.Instance == null)
        {
            Debug.LogWarning($"[{name}] QuestManager not found; notification could not be sent.");
            return;
        }

        triggered = true;
        QuestManager.Instance.NotifyAction(locationId);
    }
}
