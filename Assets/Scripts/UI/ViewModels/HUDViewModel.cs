using System;
using Reflex.Attributes;
using UnityEngine;

public class HUDViewModel : MonoBehaviour
{
    [Inject] private PlayerHealth playerHealth;
    [Inject] private PlayerStamina playerStamina;
    [Inject] private PlayerProgression playerProgression;

    /// <summary> (current, max) </summary>
    public event Action<float, float> OnHealthChanged;

    /// <summary> (current, max) </summary>
    public event Action<float, float> OnStaminaChanged;

    /// <summary> (xp miktari) </summary>
    public event Action<int> OnXPChanged;

    public float CurrentHealth => playerHealth != null ? playerHealth.CurrentHealth : 0f;
    public float MaxHealth => playerHealth != null ? playerHealth.MaxHealth : 1f;
    public float CurrentStamina => playerStamina != null ? playerStamina.CurrentStamina : 0f;
    public float MaxStamina => playerStamina != null ? playerStamina.MaxStamina : 1f;
    public int CurrentXP => playerProgression != null ? playerProgression.CurrentXP : 0;

    private float lastHealth;
    private float lastMaxHealth;

    private void OnEnable()
    {
        if (playerStamina != null)
            playerStamina.OnStaminaChanged += HandleStaminaChanged;

        if (playerProgression != null)
            playerProgression.OnXPChanged += HandleXPChanged;

        if (playerHealth != null)
        {
            playerHealth.Hurting += HandleHealthChanged;
            playerHealth.Dying += HandleHealthChanged;
            playerProgression.OnStatUpgraded += HandleStatUpgraded;
        }
    }

    private void OnDisable()
    {
        if (playerStamina != null)
            playerStamina.OnStaminaChanged -= HandleStaminaChanged;

        if (playerProgression != null)
        {
            playerProgression.OnXPChanged -= HandleXPChanged;
            playerProgression.OnStatUpgraded -= HandleStatUpgraded;
        }

        if (playerHealth != null)
        {
            playerHealth.Hurting -= HandleHealthChanged;
            playerHealth.Dying -= HandleHealthChanged;
        }
    }

    private void Start()
    {
        NotifyAll();
    }

    private void Update()
    {
        if (playerHealth == null) return;

        if (!Mathf.Approximately(lastHealth, playerHealth.CurrentHealth) ||
            !Mathf.Approximately(lastMaxHealth, playerHealth.MaxHealth))
        {
            lastHealth = playerHealth.CurrentHealth;
            lastMaxHealth = playerHealth.MaxHealth;
            OnHealthChanged?.Invoke(lastHealth, lastMaxHealth);
        }
    }

    private void HandleStaminaChanged(float current, float max)
    {
        OnStaminaChanged?.Invoke(current, max);
    }

    private void HandleXPChanged(int xp)
    {
        OnXPChanged?.Invoke(xp);
    }

    private void HandleHealthChanged()
    {
        if (playerHealth != null)
            OnHealthChanged?.Invoke(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private void HandleStatUpgraded(StatType type, float value)
    {
        if (type == StatType.Health && playerHealth != null)
            OnHealthChanged?.Invoke(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    private void NotifyAll()
    {
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        OnStaminaChanged?.Invoke(CurrentStamina, MaxStamina);
        OnXPChanged?.Invoke(CurrentXP);
    }
}