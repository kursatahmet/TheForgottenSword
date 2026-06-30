using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central, scene-level manager for all audio-visual effects.
///
/// Key design decisions:
///   • Singleton  — one instance per scene, accessible via EffectManager.Instance.
///   • Object Pooling — particle systems are never Instantiated or Destroyed at runtime;
///     they are rented from a per-prefab pool and returned when their playback ends.
///   • Data-Driven — callers only provide an EffectData asset and a world position;
///     the manager handles audio source selection, pitch randomization and pool management.
///
/// Setup: No manual placement required — like QuestManager/HitStopManager, this is a
/// lazy, self-creating Singleton. The first access to Instance finds an existing
/// EffectManager in the scene or spawns one automatically.
/// The AudioSource used for one-shot playback is created automatically at runtime.
/// </summary>
public class EffectManager : MonoBehaviour
{
    // ─── Singleton ────────────────────────────────────────────────────────────

    private static EffectManager instance;

    /// <summary>Scene-level singleton accessor. Creates an instance on first access if none exists.</summary>
    public static EffectManager Instance
    {
        get
        {
            if (instance != null)
                return instance;

            instance = FindFirstObjectByType<EffectManager>();
            if (instance != null)
                return instance;

            var go = new GameObject(nameof(EffectManager));
            instance = go.AddComponent<EffectManager>();
            return instance;
        }
    }

    // ─── Inspector ────────────────────────────────────────────────────────────

    [Header("Pool Settings")]
    [Tooltip("How many copies of each particle prefab are pre-warmed in the pool on Awake. " +
             "Increase if you expect many simultaneous identical effects.")]
    [SerializeField] private int initialPoolSizePerPrefab = 5;

    // ─── Private State ────────────────────────────────────────────────────────

    /// <summary>
    /// Dictionary mapping a particle prefab to its pool queue.
    /// Each entry holds inactive (available) instances that are waiting to be rented.
    /// </summary>
    private readonly Dictionary<ParticleSystem, Queue<ParticleSystem>> _pools =
        new Dictionary<ParticleSystem, Queue<ParticleSystem>>();

    /// <summary>Dedicated AudioSource used to play one-shot sound effects.</summary>
    private AudioSource _audioSource;

    // ─── Lifecycle ────────────────────────────────────────────────────────────

    private void Awake()
    {
        // Enforce singleton: destroy duplicate instances that may appear after scene loads.
        if (instance != null && instance != this)
        {
            Debug.LogWarning("[EffectManager] Duplicate instance detected — destroying this one.");
            Destroy(gameObject);
            return;
        }

        instance = this;

        // Attach an AudioSource component at runtime so the prefab stays lean.
        _audioSource = gameObject.AddComponent<AudioSource>();
        _audioSource.playOnAwake = false;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    // ─── Public API ───────────────────────────────────────────────────────────

    /// <summary>
    /// Plays the audio and/or particle effect described by <paramref name="data"/>
    /// at the given world <paramref name="position"/>.
    ///
    /// Audio is played as a one-shot through the manager's own AudioSource.
    /// The particle system is rented from (or added to) the internal object pool
    /// and returned automatically when playback ends.
    /// </summary>
    /// <param name="data">EffectData asset that defines what to play.</param>
    /// <param name="position">World-space position where the effect should appear.</param>
    public void PlayEffect(EffectData data, Vector3 position)
    {
        if (data == null)
        {
            Debug.LogWarning("[EffectManager] PlayEffect called with a null EffectData.");
            return;
        }

        PlayAudio(data);
        PlayParticle(data, position);
    }

    // ─── Private Helpers ──────────────────────────────────────────────────────

    /// <summary>Plays the audio clip contained in the EffectData (if any).</summary>
    private void PlayAudio(EffectData data)
    {
        if (data.AudioClip == null)
            return;

        // Apply randomized pitch before playing to add natural variety.
        _audioSource.pitch = data.RandomPitch;
        _audioSource.PlayOneShot(data.AudioClip, data.Volume);
    }

    /// <summary>
    /// Rents a particle instance from the pool, positions it, plays it,
    /// then starts a coroutine to return it once playback ends.
    /// </summary>
    private void PlayParticle(EffectData data, Vector3 position)
    {
        if (data.ParticlePrefab == null)
            return;

        ParticleSystem instance = RentFromPool(data.ParticlePrefab);
        instance.transform.position = position;
        instance.gameObject.SetActive(true);
        instance.Play();

        StartCoroutine(ReturnToPoolWhenDone(instance, data.ParticlePrefab));
    }

    // ─── Object Pool ─────────────────────────────────────────────────────────

    /// <summary>
    /// Returns an available particle instance from the pool.
    /// If the pool for this prefab is empty, a new instance is created and registered.
    /// On first access, an initial batch of instances is pre-warmed.
    /// </summary>
    private ParticleSystem RentFromPool(ParticleSystem prefab)
    {
        // First-time access: create the pool entry and pre-warm it.
        if (!_pools.ContainsKey(prefab))
        {
            _pools[prefab] = new Queue<ParticleSystem>();
            PreWarmPool(prefab);
        }

        Queue<ParticleSystem> pool = _pools[prefab];

        // Grow the pool on demand if all instances are currently in use.
        if (pool.Count == 0)
        {
            Debug.Log($"[EffectManager] Pool for '{prefab.name}' is empty — creating a new instance.");
            return CreatePooledInstance(prefab);
        }

        return pool.Dequeue();
    }

    /// <summary>Returns a particle instance back to its pool and deactivates it.</summary>
    private void ReturnToPool(ParticleSystem instance, ParticleSystem prefab)
    {
        instance.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        instance.gameObject.SetActive(false);
        _pools[prefab].Enqueue(instance);
    }

    /// <summary>
    /// Creates <see cref="initialPoolSizePerPrefab"/> inactive instances of the given prefab
    /// and stores them in the pool. Called once per unique prefab on first use.
    /// </summary>
    private void PreWarmPool(ParticleSystem prefab)
    {
        for (int i = 0; i < initialPoolSizePerPrefab; i++)
        {
            ParticleSystem instance = CreatePooledInstance(prefab);
            _pools[prefab].Enqueue(instance);
        }
    }

    /// <summary>Instantiates a particle prefab, parents it under this manager, and deactivates it.</summary>
    private ParticleSystem CreatePooledInstance(ParticleSystem prefab)
    {
        ParticleSystem instance = Instantiate(prefab, transform);
        instance.gameObject.SetActive(false);
        return instance;
    }

    // ─── Coroutines ───────────────────────────────────────────────────────────

    /// <summary>
    /// Waits until the particle system has finished playing (main module duration +
    /// the longest sub-emitter lifetime), then returns it to the pool.
    /// </summary>
    private IEnumerator ReturnToPoolWhenDone(ParticleSystem instance, ParticleSystem prefab)
    {
        // Wait while the system is still alive (emitting or particles are still visible).
        yield return new WaitWhile(() => instance.IsAlive(true));

        ReturnToPool(instance, prefab);
    }
}