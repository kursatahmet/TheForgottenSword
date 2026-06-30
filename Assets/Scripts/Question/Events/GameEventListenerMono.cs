using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// MonoBehaviour that listens to a GameEventSO channel and invokes a UnityEvent response.
/// Allows scene components to react to quest events without holding direct references
/// to the quest system.
/// </summary>
public class GameEventListenerMono : MonoBehaviour
{
    [Header("Event Channel")]
    [Tooltip("The GameEventSO channel this listener subscribes to.")]
    [SerializeField] private GameEventSO gameEvent;

    [Header("Response")]
    [Tooltip("Unity methods invoked when the event is raised.")]
    [SerializeField] private UnityEvent response;

    private void OnEnable()
    {
        if (gameEvent == null)
        {
            Debug.LogError($"[{name}] GameEventListenerMono is missing a GameEventSO reference.");
            return;
        }
        gameEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        if (gameEvent == null) return;
        gameEvent.UnregisterListener(this);
    }

    /// <summary>
    /// Called by GameEventSO when the event is raised.
    /// </summary>
    /// <param name="data">Optional data sent with the event (not forwarded to the UnityEvent).</param>
    public void OnEventRaised(object data = null)
    {
        response?.Invoke();
    }
}
