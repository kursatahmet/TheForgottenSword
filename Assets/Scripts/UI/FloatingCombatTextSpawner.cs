// The single Singleton in the scene; creates the FloatingCombatText prefab at the given world position
// and shows a brief, rising/fading combat notification text (Parry/Counter/Dodge etc.).

using UnityEngine;

public class FloatingCombatTextSpawner : MonoBehaviour
{
    public static FloatingCombatTextSpawner Instance { get; private set; }

    [SerializeField] private FloatingCombatText textPrefab;
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0.5f, 0f);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Show(string text, Vector3 worldPosition, Color color)
    {
        if (textPrefab == null)
        {
            Debug.LogWarning("[FloatingCombatTextSpawner] textPrefab is not assigned.");
            return;
        }

        FloatingCombatText instance = Instantiate(textPrefab, worldPosition + spawnOffset, Quaternion.identity);
        instance.Play(text, color);
    }
}
