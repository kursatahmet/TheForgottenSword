using UnityEngine;

public abstract class Health : MonoBehaviour, IDamageable
{
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float currentHealth;

    [Tooltip("If enabled, no damage is ever applied (full invulnerability). For things that should not react at all, like training dummies.")]
    [SerializeField] private bool infiniteHealth = false;

    [Tooltip("If enabled, damage is applied normally but when health drops to 0, instead of dying the health is automatically refilled. For the TutorialScene, so the player can take damage and learn without dying.")]
    [SerializeField] private bool reviveOnDeath = false;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsAlive => currentHealth > 0f;

    protected virtual void OnEnable()
    {
        currentHealth = maxHealth;
    }

    public virtual bool TakeDamage(float amount, Transform attacker)
    {
        if (infiniteHealth) return true;

        currentHealth -= amount;

        if (currentHealth <= 0f)
        {
            if (reviveOnDeath)
                currentHealth = maxHealth;
            else
                Die();
        }

        return true;
    }

    protected virtual void Die()
    {
        gameObject.SetActive(false);
    }

    public virtual void Heal(float amount)
    {
        if (currentHealth <= 0f) return;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }
    
    public void Kill()
    {
        if (currentHealth <= 0f) return;
        currentHealth = 0f;
        Die();
    }
}   