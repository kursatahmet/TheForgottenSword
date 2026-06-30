using UnityEngine;

[CreateAssetMenu(fileName = "BallisticArrowStrategy", menuName = "AttackStrategy/BallisticArrowStrategy")]
public class BallisticArrowStrategy : AttackStrategy
{
    [Header("Projectile")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 0.5f);

    [Header("Trajectory")]
    [SerializeField] private float flightDuration = 1.2f;

    public override void Execute(IDamageable target, Transform attacker, float damageMultiplier = 1f)
    {
        Component targetComponent = target as Component;
        if (targetComponent == null || arrowPrefab == null) return;

        Vector3 targetPos = targetComponent.transform.position;
        float facing = Mathf.Sign(targetPos.x - attacker.position.x);
        Vector2 adjustedOffset = new Vector2(spawnOffset.x * facing, spawnOffset.y);
        Vector2 startPos = (Vector2)attacker.position + adjustedOffset;

        // Parabolic trajectory calculation: based on a fixed flight duration
        float gravity = Mathf.Abs(Physics2D.gravity.y);
        float vx = (targetPos.x - startPos.x) / flightDuration;
        float vy = (targetPos.y - startPos.y) / flightDuration + 0.5f * gravity * flightDuration;

        GameObject arrow = ArrowPool.Instance.Get(arrowPrefab, startPos, Quaternion.identity);

        ArrowProjectile projectile = arrow.GetComponent<ArrowProjectile>();
        projectile.Initialize(damage * damageMultiplier, attacker, arrowPrefab, knockbackForce, knockbackDuration);

        Rigidbody2D rb = arrow.GetComponent<Rigidbody2D>();
        rb.gravityScale = 1f;
        rb.linearVelocity = new Vector2(vx, vy);
    }
}
