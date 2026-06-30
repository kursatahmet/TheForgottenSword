using UnityEngine;

[CreateAssetMenu(fileName = "FlatArrowStrategy", menuName = "AttackStrategy/FlatArrowStrategy")]
public class FlatArrowStrategy : AttackStrategy
{
    [Header("Projectile")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Vector2 spawnOffset = new Vector2(0.5f, 0f);

    [Header("Speed")]
    [SerializeField] private float arrowSpeed = 15f;

    public override void Execute(IDamageable target, Transform attacker, float damageMultiplier = 1f)
    {
        Component targetComponent = target as Component;
        if (targetComponent == null || arrowPrefab == null) return;

        Vector3 targetPos = targetComponent.transform.position;
        float facing = Mathf.Sign(targetPos.x - attacker.position.x);
        Vector2 adjustedOffset = new Vector2(spawnOffset.x * facing, spawnOffset.y);
        Vector2 startPos = (Vector2)attacker.position + adjustedOffset;

        Vector2 direction = new Vector2(facing, 0f);

        GameObject arrow = ArrowPool.Instance.Get(arrowPrefab, startPos, Quaternion.identity);

        ArrowProjectile projectile = arrow.GetComponent<ArrowProjectile>();
        projectile.Initialize(damage * damageMultiplier, attacker, arrowPrefab, knockbackForce, knockbackDuration);

        Rigidbody2D rb = arrow.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = direction * arrowSpeed;
    }
}
