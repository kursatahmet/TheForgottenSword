using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ScriptableObject-based central event channel.
/// Broadcasts messages to registered listeners, enabling decoupled communication
/// between systems without direct references.
/// </summary>
[CreateAssetMenu(fileName = "GameEventSO", menuName = "Question/Events/Game Event")]
public class GameEventSO : ScriptableObject
{
    private readonly List<GameEventListenerMono> listeners = new();

    /// <summary>
    /// Notifies all registered listeners that the event has been raised.
    /// </summary>
    /// <param name="data">Optional data passed to each listener.</param>
    public void Raise(object data = null)
    {
        // Iterate backwards so listeners can safely unregister themselves inside OnEventRaised.
        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            if (listeners[i] == null)
            {
                listeners.RemoveAt(i);
                continue;
            }
            listeners[i].OnEventRaised(data);
        }
    }

    /// <summary>
    /// Registers a listener on this channel.
    /// </summary>
    public void RegisterListener(GameEventListenerMono listener)
    {
        if (listener == null)
        {
            Debug.LogWarning($"[{name}] Cannot register a null listener.");
            return;
        }
        if (!listeners.Contains(listener))
            listeners.Add(listener);
    }

    /// <summary>
    /// Removes a listener from this channel.
    /// </summary>
    public void UnregisterListener(GameEventListenerMono listener)
    {
        if (listener == null) return;
        listeners.Remove(listener);
    }

    private void OnEnable()
    {
        // Clear stale references from a previous domain on Play Mode entry.
        listeners.Clear();
    }
}
