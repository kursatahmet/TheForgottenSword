using UnityEngine;

/// <summary>
/// Notifies QuestManager when this enemy dies.
/// Subscribes to EnemyHealth.OnDeath and uses enemyTypeId as the action identifier.
/// Attach this component to enemy prefabs.
/// </summary>
[RequireComponent(typeof(EnemyHealth))]
public class EnemyKillNotifier : MonoBehaviour
{
    [Header("Quest Notification")]
    [Tooltip("Identifier that must match KillEnemyActionSO.enemyType exactly (e.g. 'Goblin', 'BlackKnight').")]
    [SerializeField] private string enemyTypeId;

    private EnemyHealth enemyHealth;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        if (enemyHealth == null) return;
        enemyHealth.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (enemyHealth == null) return;
        enemyHealth.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (string.IsNullOrEmpty(enemyTypeId))
        {
            Debug.LogWarning($"[{name}] EnemyKillNotifier has no enemyTypeId assigned.");
            return;
        }

        if (QuestManager.Instance == null)
        {
            Debug.LogWarning($"[{name}] QuestManager not found; notification could not be sent.");
            return;
        }

        QuestManager.Instance.NotifyAction(enemyTypeId);
    }
}
