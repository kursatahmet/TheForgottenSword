using UnityEngine;

[RequireComponent(typeof(PlayerProgression))]
public class StatUpgradeNotifier : MonoBehaviour
{
    [SerializeField] private GameEventSO onStatUpgraded;

    private PlayerProgression progression;

    private void Awake()
    {
        progression = GetComponent<PlayerProgression>();
    }

    private void OnEnable()
    {
        progression.OnStatUpgraded += HandleUpgrade;
    }

    private void OnDisable()
    {
        progression.OnStatUpgraded -= HandleUpgrade;
    }

    private void HandleUpgrade(StatType type, float value)
    {
        onStatUpgraded?.Raise();
    }
}
