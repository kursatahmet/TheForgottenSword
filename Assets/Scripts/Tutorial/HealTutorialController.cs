using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

/// <summary>
/// Bridge component that teaches the healing item (PlayerHealingItem) system in the TutorialScene.
/// Provides two Yarn commands (same instance-command convention as startMonolog/loadScene — the first
/// word in the Yarn call is the name of the GameObject this component is on, e.g. "HealTutorial"):
///
///   &lt;&lt;damagePlayer HealTutorial&gt;&gt;  : Lowers the player's health to the target fraction (for the tutorial).
///   &lt;&lt;waitForHeal HealTutorial&gt;&gt;   : BLOCKS the dialogue until the player uses a healing item
///                                      with R (a command that returns an IEnumerator).
///
/// Because PlayerControl disables the entire "Player" input map during dialogue (the R key is on that
/// map too), waitForHeal listens for R with its own independent InputAction without touching PlayerInput
/// at all — so movement/attack are not re-enabled and there is no risk of double-healing via PlayerInput.OnHeal.
/// </summary>
public class HealTutorialController : MonoBehaviour
{
    [Header("References (auto-found if left empty)")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerHealingItem healingItem;

    [Tooltip("Used to read the control path the Heal action is bound to; if empty, the standalone InputAction falls back to the default binding.")]
    [SerializeField] private PlayerInput playerInput;

    [Header("Tutorial Settings")]
    [Tooltip("When damagePlayer is called, the player is lowered to this fraction of their max health.")]
    [SerializeField, Range(0.05f, 0.95f)] private float targetHealthFraction = 0.4f;

    [Tooltip("The name of the Heal action in the input map (to read the binding path).")]
    [SerializeField] private string healActionName = "Heal";

    [Tooltip("Fallback control path used if the Heal action's binding cannot be read.")]
    [SerializeField] private string fallbackHealBinding = "<Keyboard>/r";

    private void EnsureRefs()
    {
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (healingItem == null) healingItem = FindFirstObjectByType<PlayerHealingItem>();
        if (playerInput == null) playerInput = FindFirstObjectByType<PlayerInput>();
    }

    /// <summary>
    /// Lowers the player's health to the <see cref="targetHealthFraction"/> of their max health
    /// (does nothing if it is already lower). Because it goes through PlayerHealth.TakeDamage,
    /// the hurt animation/camera shake are also triggered.
    /// </summary>
    [YarnCommand("damagePlayer")]
    public void DamagePlayer()
    {
        EnsureRefs();
        if (playerHealth == null)
        {
            Debug.LogWarning($"[{name}] HealTutorialController: PlayerHealth not found, damagePlayer skipped.");
            return;
        }

        float target = playerHealth.MaxHealth * targetHealthFraction;
        float amount = playerHealth.CurrentHealth - target;
        if (amount <= 0f) return;

        playerHealth.TakeDamage(amount, null);
    }

    /// <summary>
    /// Blocks the dialogue until the player successfully uses a healing item with R.
    /// Yarn waits for commands that return an IEnumerator until the coroutine finishes.
    /// </summary>
    [YarnCommand("waitForHeal")]
    public IEnumerator WaitForHeal()
    {
        EnsureRefs();
        if (playerHealth == null || healingItem == null)
        {
            Debug.LogWarning($"[{name}] HealTutorialController: PlayerHealth/PlayerHealingItem not found, waitForHeal skipped (soft-lock prevented).");
            yield break;
        }

        // Read the Heal action's actual binding (it may have been rebound), and create our own
        // InputAction completely independent of PlayerInput.
        string bindingPath = fallbackHealBinding;
        if (playerInput != null)
        {
            InputAction configured = playerInput.actions.FindAction(healActionName);
            if (configured != null && configured.bindings.Count > 0)
                bindingPath = configured.bindings[0].effectivePath;
        }

        var healPoll = new InputAction("HealTutorialPoll", InputActionType.Button, bindingPath);
        healPoll.Enable();

        try
        {
            // Wait until the player presses R and successfully uses a healing item.
            bool healed = false;
            while (!healed)
            {
                if (healPoll.WasPerformedThisFrame())
                    healed = healingItem.TryUseHeal();

                yield return null;
            }
        }
        finally
        {
            healPoll.Disable();
            healPoll.Dispose();
        }
    }
}
