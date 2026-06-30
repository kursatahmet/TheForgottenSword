using UnityEngine;

/// <summary>
/// Instantly kills anything that enters the area which has a Health component (or is a child
/// object whose Health lives on one of its parents, e.g. hitbox/collider children).
/// Requires a Collider2D set to Is Trigger.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class KillZone : MonoBehaviour
{
    private void Awake()
    {
        var col = GetComponent<Collider2D>();
        if (!col.isTrigger)
            Debug.LogWarning($"[{name}] KillZone: the Collider2D must have 'Is Trigger' enabled.");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var health = other.GetComponentInParent<Health>();
        if (health == null) return;

        health.Kill();
    }
}