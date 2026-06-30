using UnityEngine;

/// <summary>
/// Data container (ScriptableObject) that defines a single audio-visual effect.
/// Create instances via Assets > Create > Effects > Effect Data in the Project window.
/// Both character-specific and world effects share this same data type, keeping the
/// system unified and data-driven.
/// </summary>
[CreateAssetMenu(fileName = "NewEffectData", menuName = "Effects/Effect Data")]
public class EffectData : ScriptableObject
{
    // ─── Audio ───────────────────────────────────────────────────────────────

    [Header("Audio")]
    [Tooltip("The audio clip to play when this effect is triggered. Leave null to skip audio.")]
    [SerializeField] private AudioClip audioClip;

    [Tooltip("Playback volume (0 = silent, 1 = full volume).")]
    [SerializeField] [Range(0f, 1f)] private float volume = 1f;

    [Tooltip("Minimum random pitch applied each time the effect plays. Adds variety to repeated sounds.")]
    [SerializeField] [Range(0.1f, 3f)] private float pitchMin = 0.9f;

    [Tooltip("Maximum random pitch applied each time the effect plays.")]
    [SerializeField] [Range(0.1f, 3f)] private float pitchMax = 1.1f;

    // ─── Visual ──────────────────────────────────────────────────────────────

    [Header("Visual")]
    [Tooltip("Particle System prefab to spawn at the effect position. Leave null to skip visuals.")]
    [SerializeField] private ParticleSystem particlePrefab;

    // ─── Public Accessors ────────────────────────────────────────────────────

    /// <summary>Audio clip played by this effect. Can be null (audio-only or visual-only effects).</summary>
    public AudioClip AudioClip => audioClip;

    /// <summary>Playback volume in the 0–1 range.</summary>
    public float Volume => volume;

    /// <summary>Returns a random pitch value between PitchMin and PitchMax each time it is accessed.</summary>
    public float RandomPitch => Random.Range(pitchMin, pitchMax);

    /// <summary>Particle System prefab. Can be null (audio-only effects).</summary>
    public ParticleSystem ParticlePrefab => particlePrefab;
}