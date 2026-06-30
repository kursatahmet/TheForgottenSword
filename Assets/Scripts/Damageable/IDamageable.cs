using UnityEngine;

public interface IDamageable
{
    /// <summary>
    /// Applies the damage. Returns a bool to indicate whether the damage was actually processed
    /// (e.g. not ignored by a dodge) — callers use this to trigger side effects such as knockback
    /// only when the damage actually went through.
    /// </summary>
    public bool TakeDamage(float amount, Transform attacker);
}