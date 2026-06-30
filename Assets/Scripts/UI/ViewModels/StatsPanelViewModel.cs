using System;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.InputSystem;

public class StatsPanelViewModel : MonoBehaviour
{
    [Inject] private PlayerProgression playerProgression;

    [SerializeField] private MenuManager menuManager;

    /// <summary> Fired when the panel opens or closes. </summary>
    public event Action<bool> OnPanelToggled;

    /// <summary> Fired when any stat or XP changes. </summary>
    public event Action OnDataChanged;

    public bool IsOpen { get; private set; }

    public int CurrentXP => playerProgression != null ? playerProgression.CurrentXP : 0;

    private void OnEnable()
    {
        if (playerProgression != null)
        {
            playerProgression.OnXPChanged += HandleDataChanged;
            playerProgression.OnStatUpgraded += HandleStatChanged;
        }
    }

    private void OnDisable()
    {
        if (playerProgression != null)
        {
            playerProgression.OnXPChanged -= HandleDataChanged;
            playerProgression.OnStatUpgraded -= HandleStatChanged;
        }
    }

    public void OnToggleStats(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (!IsOpen && menuManager != null && menuManager.IsAnyPanelOpen) return;

        IsOpen = !IsOpen;
        OnPanelToggled?.Invoke(IsOpen);

        if (IsOpen)
            OnDataChanged?.Invoke();
    }

    /// <summary> For closing the panel externally while it is open (e.g. when a dialogue starts). </summary>
    public void ForceClose()
    {
        if (!IsOpen) return;

        IsOpen = false;
        OnPanelToggled?.Invoke(false);
    }

    public float GetStatValue(StatType type)
    {
        return playerProgression != null ? playerProgression.GetStatValue(type) : 0f;
    }

    public int GetUpgradeCount(StatType type)
    {
        return playerProgression != null ? playerProgression.GetUpgradeCount(type) : 0;
    }

    public int GetMaxUpgrades(StatType type)
    {
        if (playerProgression == null) return 0;
        // Accessing the definition through PlayerProgression
        // The ViewModel derives the maxUpgrade info from IsStatMaxed and CanUpgrade
        return playerProgression.IsStatMaxed(type) ? GetUpgradeCount(type) : GetUpgradeCount(type) + 1;
    }

    public bool CanUpgrade(StatType type)
    {
        return playerProgression != null && playerProgression.CanUpgrade(type);
    }

    public int GetUpgradeCost(StatType type)
    {
        return playerProgression != null ? playerProgression.GetUpgradeCost(type) : 0;
    }

    public bool IsMaxed(StatType type)
    {
        return playerProgression != null && playerProgression.IsStatMaxed(type);
    }

    public void RequestUpgrade(StatType type)
    {
        if (playerProgression == null) return;
        playerProgression.UpgradeStat(type);
    }

    private void HandleDataChanged(int _) => OnDataChanged?.Invoke();
    private void HandleStatChanged(StatType _, float __) => OnDataChanged?.Invoke();
}
