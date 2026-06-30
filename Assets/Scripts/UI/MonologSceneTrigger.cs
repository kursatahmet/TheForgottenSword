using UnityEngine;
using Yarn.Unity;

/// <summary>
/// Placed at a level's exit point. Hands off the configured Yarn node and the
/// next scene name to MonologTransitionRequest, which loads the shared
/// "MonologTransition" scene. Can be triggered physically (player entering a
/// Collider2D), from a Yarn script via
/// "&lt;&lt;startMonolog GameObjectName&gt;&gt;" (same convention as SceneLoader's
/// "&lt;&lt;loadScene GameObjectName&gt;&gt;"), or automatically when a boss dies
/// (bossHealth.OnDeath) - e.g. for the BossField -> ending-choice monolog.
/// Optional withDelay/delaySeconds (same pattern as SceneLoader) defers the
/// handoff so a fade-out can cover the cut instead of it happening instantly.
/// </summary>
public class MonologSceneTrigger : MonoBehaviour
{
    [SerializeField] private string nodeName;
    [SerializeField] private string nextSceneName;

    [Tooltip("If true, the transition fires automatically when bossHealth (or, if unassigned, the scene's only EnemyHealth) dies. Leave false for physical/Yarn-command triggers.")]
    [SerializeField] private bool autoFindBossHealth;
    [SerializeField] private EnemyHealth bossHealth;

    [Tooltip("When true, a short delay is added before starting the transition (useful so a fade-out can cover the cut).")]
    [SerializeField] private bool withDelay;

    [SerializeField] private float delaySeconds = 0.5f;

    private bool triggered;

    private void OnEnable()
    {
        if (!autoFindBossHealth) return;

        if (bossHealth == null)
            bossHealth = FindAnyObjectByType<EnemyHealth>();

        if (bossHealth != null)
            bossHealth.OnDeath += TriggerTransition;
    }

    private void OnDisable()
    {
        if (bossHealth != null)
            bossHealth.OnDeath -= TriggerTransition;
    }

    [YarnCommand("startMonolog")]
    public void TriggerTransition()
    {
        if (triggered) return;
        triggered = true;

        if (withDelay)
            StartCoroutine(BeginWithDelay());
        else
            MonologTransitionRequest.Begin(nodeName, nextSceneName);
    }

    private System.Collections.IEnumerator BeginWithDelay()
    {
        yield return new WaitForSeconds(delaySeconds);
        MonologTransitionRequest.Begin(nodeName, nextSceneName);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;

        if (collision.GetComponent<IControllable>() != null)
            TriggerTransition();
    }
}
