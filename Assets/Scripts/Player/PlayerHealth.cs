using System.Collections;
using Reflex.Attributes;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : Health
{
    [Inject] private PlayerMovement playerMovement;
    [Inject] private PlayerProgression playerProgression;

    [SerializeField] private CinemachineImpulseSource hurtImpulseSource;
    [SerializeField] private float impulseForcePerDamage = 0.05f;
    [SerializeField] private float maxImpulseForce = 2f;
    [SerializeField] private GameObject releaseObject;

    public event UnityAction Hurting;
    public event UnityAction Dying;

    private float baseMaxHealth;

    protected override void OnEnable()
    {
        baseMaxHealth = maxHealth;
        base.OnEnable();

        if (playerProgression != null)
        {
            playerProgression.OnStatUpgraded += OnStatUpgraded;
            ApplyHealthBonus();
        }
    }

    private void OnDisable()
    {
        if (playerProgression != null)
            playerProgression.OnStatUpgraded -= OnStatUpgraded;
    }

    private void OnStatUpgraded(StatType type, float newValue)
    {
        if (type == StatType.Health)
            ApplyHealthBonus();
    }

    private void ApplyHealthBonus()
    {
        float bonus = playerProgression.GetStatBonus(StatType.Health);
        float newMax = baseMaxHealth + bonus;
        currentHealth += newMax - maxHealth;
        maxHealth = newMax;
    }

    public override bool TakeDamage(float amount, Transform attacker)
    {
        if (playerMovement != null && playerMovement.IsDodging)
        {
            Vector3 midpoint = attacker != null ? (transform.position + attacker.position) * 0.5f : transform.position;
            FloatingCombatTextSpawner.Instance?.Show(LocalizationManager.Get("combat.dodge"), midpoint, Color.cyan);
            Debug.Log("Dodged Damage!");
            return false;
        }

        Hurting?.Invoke();

        if (hurtImpulseSource != null)
        {
            float force = Mathf.Min(amount * impulseForcePerDamage, maxImpulseForce);
            hurtImpulseSource.GenerateImpulse(force);
        }

        return base.TakeDamage(amount, attacker);
    }

    protected override void Die()
    {
        Dying?.Invoke();
        if(releaseObject != null) releaseObject.transform.SetParent(null);
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(2f);
        base.Die();
    }
}
