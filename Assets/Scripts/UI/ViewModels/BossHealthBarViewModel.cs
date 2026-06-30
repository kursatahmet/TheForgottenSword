// ViewModel that feeds the boss's health bar UI.
// Unlike PlayerHealth it is not injected via Reflex DI; because the boss is a single special instance
// in the scene, a direct SerializeField reference is used, like the other Boss components
// (BossAnimation, BossCombatHandler).

using System;
using UnityEngine;

public class BossHealthBarViewModel : MonoBehaviour
{
    [SerializeField] private EnemyHealth health;
    [SerializeField] private string bossName = "Black Knight";

    /// <summary> (current, max) </summary>
    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;

    public string BossName => bossName;

    private float lastHealth;
    private float lastMaxHealth;

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnHurt += HandleHealthChanged;
            health.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.OnHurt -= HandleHealthChanged;
            health.OnDeath -= HandleDeath;
        }
    }

    private void Start()
    {
        HandleHealthChanged();
    }

    private void Update()
    {
        if (health == null) return;

        if (!Mathf.Approximately(lastHealth, health.CurrentHealth) ||
            !Mathf.Approximately(lastMaxHealth, health.MaxHealth))
        {
            HandleHealthChanged();
        }
    }

    private void HandleHealthChanged()
    {
        if (health == null) return;

        lastHealth = health.CurrentHealth;
        lastMaxHealth = health.MaxHealth;
        OnHealthChanged?.Invoke(lastHealth, lastMaxHealth);
    }

    private void HandleDeath()
    {
        OnDeath?.Invoke();
    }
}
