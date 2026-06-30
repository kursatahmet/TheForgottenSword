// Component that visually signals the enemy's attack telegraph.
// Subscribes to the EnemyCombatHandler.OnTelegraphStart/OnTelegraphEnd events,
// tints the body color to a reddish shade and shows the exclamation icon above the head.

using UnityEngine;

public class EnemyAttackTelegraph : MonoBehaviour
{
    [Header("Dependencies")]
    [SerializeField] private EnemyCombatHandler combatHandler;
    [SerializeField] private SpriteRenderer bodySprite;
    [SerializeField] private GameObject warningIcon;

    [Header("Visual Settings")]
    [SerializeField] private Color telegraphColor = new Color(1f, 0.35f, 0.35f);

    private Color originalColor;

    private void Awake()
    {
        if (bodySprite != null)
            originalColor = bodySprite.color;

        if (warningIcon != null)
            warningIcon.SetActive(false);
    }

    private void OnEnable()
    {
        if (combatHandler == null) return;

        combatHandler.OnTelegraphStart += HandleTelegraphStart;
        combatHandler.OnTelegraphEnd += HandleTelegraphEnd;
    }

    private void OnDisable()
    {
        if (combatHandler == null) return;

        combatHandler.OnTelegraphStart -= HandleTelegraphStart;
        combatHandler.OnTelegraphEnd -= HandleTelegraphEnd;
    }

    private void HandleTelegraphStart()
    {
        if (bodySprite != null)
            bodySprite.color = telegraphColor;

        if (warningIcon != null)
            warningIcon.SetActive(true);
    }

    private void HandleTelegraphEnd()
    {
        if (bodySprite != null)
            bodySprite.color = originalColor;

        if (warningIcon != null)
            warningIcon.SetActive(false);
    }
}
