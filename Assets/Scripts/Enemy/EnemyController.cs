using Reflex.Attributes;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Attack State")]
    public EnemyAttackState state = EnemyAttackState.Idle;

    [Header("Attack Strategy")]
    public AttackStrategy strategy;

    [Header("Patrol Settings")]
    public Transform[] PatrolPoints;
    public float PatrolSpeed = 2f;

    [Header("Chase Settings")]
    public float ChaseSpeed = 4f;
    public float StopDistance = 1.5f;

    [Header("Detection")]
    public float DetectionRange = 8f;
    [Tooltip("Chase give-up range — hysteresis margin. Must be larger than DetectionRange so there is no oscillation at the detection boundary.")]
    public float ChaseGiveUpRange = 11f;
    public LayerMask PlayerLayer;
    public float AttackRange = 1.5f;

    [HideInInspector] public int CurrentPatrolIndex = 0;
    private void OnDrawGizmosSelected()
    {
        // Draws the detection circle while the enemy is selected
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, DetectionRange);
        Gizmos.color = new Color(1f, 0.5f, 0f); // orange — chase give-up range (hysteresis)
        Gizmos.DrawWireSphere(transform.position, ChaseGiveUpRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
}
