using System;
using Reflex.Attributes;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [Header("Stamina Settings")]
    [SerializeField] private float baseMaxStamina = 100f;
    [SerializeField] private float baseRegenRate = 15f;
    [SerializeField] private float baseRegenDelay = 1f;
    [SerializeField] private bool infiniteStamina = false;

    [Header("Upgrade Bonuses (per tier)")]
    [Tooltip("Amount added to the regen rate on each stamina upgrade.")]
    [SerializeField] private float regenRatePerUpgrade = 5f;
    [Tooltip("Amount subtracted from the regen delay on each stamina upgrade.")]
    [SerializeField] private float regenDelayPerUpgrade = 0.15f;
    [Tooltip("The lowest value the regen delay can drop to.")]
    [SerializeField] private float minRegenDelay = 0.2f;

    [Inject] private PlayerProgression playerProgression;

    private float currentStamina;
    private float maxStamina;
    private float regenRate;
    private float regenDelay;
    private float regenTimer;

    public float CurrentStamina => currentStamina;
    public float MaxStamina => maxStamina;

    /// <summary>
    /// Fired when stamina changes. (current, maximum)
    /// </summary>
    public event Action<float, float> OnStaminaChanged;

    private void Awake()
    {
        maxStamina = baseMaxStamina;
        regenRate = baseRegenRate;
        regenDelay = baseRegenDelay;
        currentStamina = maxStamina;
    }

    private void OnEnable()
    {
        if (playerProgression != null)
        {
            playerProgression.OnStatUpgraded += OnStatUpgraded;
            ApplyStaminaBonus();
        }
    }

    private void OnDisable()
    {
        if (playerProgression != null)
            playerProgression.OnStatUpgraded -= OnStatUpgraded;
    }

    private void Update()
    {
        if (regenTimer > 0f)
        {
            regenTimer -= Time.deltaTime;
            return;
        }

        if (currentStamina < maxStamina)
        {
            currentStamina = Mathf.Min(currentStamina + regenRate * Time.deltaTime, maxStamina);
            OnStaminaChanged?.Invoke(currentStamina, maxStamina);
        }
    }

    /// <summary>
    /// Consumes the given amount of stamina. Returns true if there is enough stamina.
    /// </summary>
    public bool TryConsume(float amount)
    {
        if (infiniteStamina) return true;
        
        if (currentStamina < amount) return false;

        currentStamina -= amount;
        regenTimer = regenDelay;
        OnStaminaChanged?.Invoke(currentStamina, maxStamina);
        return true;
    }

    /// <summary>
    /// Is there at least the given amount of stamina?
    /// </summary>
    public bool HasEnough(float amount)
    {
        return currentStamina >= amount;
    }

    private void OnStatUpgraded(StatType type, float newValue)
    {
        if (type == StatType.Stamina)
            ApplyStaminaBonus();
    }

    private void ApplyStaminaBonus()
    {
        float bonus = playerProgression.GetStatBonus(StatType.Stamina);
        float newMax = baseMaxStamina + bonus;
        currentStamina += newMax - maxStamina;
        maxStamina = newMax;

        int upgrades = playerProgression.GetUpgradeCount(StatType.Stamina);
        regenRate = baseRegenRate + regenRatePerUpgrade * upgrades;
        regenDelay = Mathf.Max(minRegenDelay, baseRegenDelay - regenDelayPerUpgrade * upgrades);

        OnStaminaChanged?.Invoke(currentStamina, maxStamina);
    }
}
