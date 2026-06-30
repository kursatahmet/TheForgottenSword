using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SettingsPanelViewModel : MonoBehaviour
{
    [SerializeField] private MenuManager menuManager;

    /// <summary> Fired when the panel opens or closes. </summary>
    public event Action<bool> OnPanelToggled;

    public bool IsOpen { get; private set; }

    public void OnToggleSettings(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (!IsOpen && menuManager != null && menuManager.IsAnyPanelOpen) return;

        IsOpen = !IsOpen;
        OnPanelToggled?.Invoke(IsOpen);
    }

    /// <summary> For closing the panel externally while it is open (e.g. when a dialogue starts). </summary>
    public void ForceClose()
    {
        if (!IsOpen) return;

        IsOpen = false;
        OnPanelToggled?.Invoke(false);
    }
}
