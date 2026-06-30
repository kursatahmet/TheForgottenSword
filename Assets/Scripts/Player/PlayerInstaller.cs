using Reflex.Core;
using UnityEngine;

public class PlayerInstaller : MonoBehaviour, IInstaller
{
    private static PlayerInstaller instance;

    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerProgression playerProgression;
    [SerializeField] private PlayerStamina playerStamina;
    [SerializeField] private PlayerHealingItem playerHealingItem;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        transform.SetParent(null, true);
        DontDestroyOnLoad(gameObject);
    }

    public void InstallBindings(ContainerBuilder builder)
    {
        builder.RegisterValue(playerMovement);
        builder.RegisterValue(playerAttack);
        builder.RegisterValue(playerHealth);
        builder.RegisterValue(playerProgression);
        builder.RegisterValue(playerStamina);
        builder.RegisterValue(playerHealingItem);
    }
}
