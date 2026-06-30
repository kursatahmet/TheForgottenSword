using System;
using Reflex.Attributes;
using UnityEngine;

public class HealItemViewModel : MonoBehaviour
{
    [Inject] private PlayerHealingItem playerHealingItem;

    /// <summary> (kalan sarj sayisi) </summary>
    public event Action<int> OnChargesChanged;

    public int CurrentCharges => playerHealingItem != null ? playerHealingItem.CurrentCharges : 0;

    private void OnEnable()
    {
        if (playerHealingItem != null)
            playerHealingItem.OnChargesChanged += HandleChargesChanged;
    }

    private void OnDisable()
    {
        if (playerHealingItem != null)
            playerHealingItem.OnChargesChanged -= HandleChargesChanged;
    }

    private void Start()
    {
        OnChargesChanged?.Invoke(CurrentCharges);
    }

    private void HandleChargesChanged(int charges)
    {
        OnChargesChanged?.Invoke(charges);
    }
}
