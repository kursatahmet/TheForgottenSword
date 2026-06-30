using Reflex.Attributes;
using UnityEngine;

/// <summary>
/// Gives XP to the player when the enemy dies.
/// Added to every enemy prefab.
/// </summary>
public class EnemyXPReward : MonoBehaviour
{
    [Header("XP Reward")]
    [SerializeField] private int xpReward = 1;

    [Inject] private PlayerProgression playerProgression;

    private EnemyHealth enemyHealth;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDeath += GiveXP;
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDeath -= GiveXP;
    }

    private void GiveXP()
    {
        if (playerProgression != null)
            playerProgression.AddXP(xpReward);
    }
}
