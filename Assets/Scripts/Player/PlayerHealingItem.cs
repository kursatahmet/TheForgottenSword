using System;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealingItem : MonoBehaviour
{
    [Header("Healing Settings")]
    [SerializeField] private int startingCharges = 3;
    [SerializeField] private float healAmount = 30f;

    [Inject] private PlayerHealth playerHealth;

    private int currentCharges;

    public int CurrentCharges => currentCharges;
    public int MaxCharges => startingCharges;

    /// <summary> Fired when the remaining charge count changes. </summary>
    public event Action<int> OnChargesChanged;

    private void OnEnable()
    {
        currentCharges = startingCharges;
        OnChargesChanged?.Invoke(currentCharges);
    }

    public void OnHeal(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        TryUseHeal();
    }

    /// <summary>
    /// Spends one healing charge and restores the player's health.
    /// Does nothing if there are no charges, no player, or the health is already full.
    /// Returns true if healing happened (so different callers, such as the input-listening code
    /// and the tutorial system, can share the same logic).
    /// </summary>
    public bool TryUseHeal()
    {
        if (currentCharges <= 0) return false;
        if (playerHealth == null) return false;
        if (playerHealth.CurrentHealth >= playerHealth.MaxHealth) return false;

        playerHealth.Heal(healAmount);
        currentCharges--;
        OnChargesChanged?.Invoke(currentCharges);
        return true;
    }
}
