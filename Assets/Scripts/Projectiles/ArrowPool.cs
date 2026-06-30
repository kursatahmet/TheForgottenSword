using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

// Added to the scene once. Strategy ScriptableObjects get and return arrows through this singleton.
public class ArrowPool : MonoBehaviour
{
    public static ArrowPool Instance { get; private set; }

    [SerializeField] private int prewarmCount = 50;

    // A separate pool for each prefab
    private readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Gets an arrow from the prefab's pool. Creates and pre-warms the pool if it does not exist.
    /// </summary>
    public GameObject Get(GameObject prefab, Vector2 position, Quaternion rotation)
    {
        ObjectPool<GameObject> pool = GetOrCreatePool(prefab);
        GameObject arrow = pool.Get();
        arrow.transform.SetPositionAndRotation(position, rotation);
        return arrow;
    }

    /// <summary>
    /// Returns the arrow to the pool and disables it.
    /// </summary>
    public void Release(GameObject prefab, GameObject arrow)
    {
        if (pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            pool.Release(arrow);
        else
            Destroy(arrow); // Safe fallback if the pool is not found
    }

    private ObjectPool<GameObject> GetOrCreatePool(GameObject prefab)
    {
        if (pools.TryGetValue(prefab, out ObjectPool<GameObject> existing))
            return existing;

        ObjectPool<GameObject> newPool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(prefab),
            actionOnGet: obj => obj.SetActive(true),
            actionOnRelease: obj =>
            {
                obj.SetActive(false);
                obj.transform.SetParent(transform); // Keep it under the pool object
            },
            actionOnDestroy: obj => Destroy(obj),
            defaultCapacity: prewarmCount
        );

        pools[prefab] = newPool;
        Prewarm(newPool);
        return newPool;
    }

    private void Prewarm(ObjectPool<GameObject> pool)
    {
        var buffer = new List<GameObject>(prewarmCount);
        for (int i = 0; i < prewarmCount; i++)
            buffer.Add(pool.Get());
        foreach (GameObject obj in buffer)
            pool.Release(obj);
    }
}
