using UnityEngine;

/// <summary>
/// Bridge between Unity's Animation Event system and the central EffectManager.
///
/// Attach this component to any character (player, enemy, NPC) whose animator
/// needs to fire audio-visual effects at precise moments in an animation clip.
///
/// How to wire up:
///   1. Add this component to the character's root GameObject.
///   2. Assign one or more EffectData assets in the Inspector.
///   3. Open the Animation window, select the clip (e.g. LightAttack.anim),
///      navigate to the desired frame, and add an Animation Event.
///   4. Set the event's Function to one of the trigger methods below.
/// </summary>
public class AnimationEffectTrigger : MonoBehaviour
{
    // ─── Inspector ────────────────────────────────────────────────────────────

    [Header("Effect Slots")]
    [Tooltip("Primary effect — played by TriggerEffect() and TriggerEffectAt(int index=0). " +
             "Also used as the default when index 0 is not provided explicitly.")]
    [SerializeField] private EffectData defaultEffect;

    [Tooltip("Optional additional effects that can be addressed by index via TriggerEffectAt(int index). " +
             "Index 0 maps to defaultEffect; indices 1+ map to this array starting at 0.")]
    [SerializeField] private EffectData[] additionalEffects;

    // ─── Animation Event Entry Points ─────────────────────────────────────────

    /// <summary>
    /// Plays the <see cref="defaultEffect"/> at this GameObject's current world position.
    ///
    /// Animation Event binding:
    ///   Function → TriggerEffect   (no parameters needed)
    /// </summary>
    public void TriggerEffect()
    {
        PlayEffect(defaultEffect);
    }

    /// <summary>
    /// Plays an effect by slot index:
    ///   • index 0  → <see cref="defaultEffect"/>
    ///   • index 1+ → <see cref="additionalEffects"/>[index - 1]
    ///
    /// Animation Event binding:
    ///   Function → TriggerEffectAt   Int parameter → slot index
    ///
    /// This lets a single Animator controller trigger different effects
    /// (e.g. swing sound on frame 3 and impact spark on frame 8) without
    /// requiring multiple components.
    /// </summary>
    /// <param name="index">Zero-based slot index.</param>
    public void TriggerEffectAt(int index)
    {
        if (index == 0)
        {
            PlayEffect(defaultEffect);
            return;
        }

        int arrayIndex = index - 1;

        if (additionalEffects == null || arrayIndex >= additionalEffects.Length)
        {
            Debug.LogWarning(
                $"[AnimationEffectTrigger] Effect index {index} is out of range on '{gameObject.name}'. " +
                $"additionalEffects has {(additionalEffects?.Length ?? 0)} entries.");
            return;
        }

        PlayEffect(additionalEffects[arrayIndex]);
    }

    // ─── Private Helpers ──────────────────────────────────────────────────────

    /// <summary>
    /// Validates the EffectManager singleton and delegates playback.
    /// The effect spawns at this transform's world position, which makes it
    /// follow the character automatically without any extra positioning logic.
    /// </summary>
    private void PlayEffect(EffectData data)
    {
        if (data == null)
        {
            Debug.LogWarning(
                $"[AnimationEffectTrigger] Triggered effect on '{gameObject.name}' but the EffectData slot is null.");
            return;
        }

        if (EffectManager.Instance == null)
        {
            Debug.LogError(
                "[AnimationEffectTrigger] EffectManager.Instance is null. " +
                "Make sure an EffectManager is present in the scene.");
            return;
        }

        EffectManager.Instance.PlayEffect(data, transform.position);
    }
}