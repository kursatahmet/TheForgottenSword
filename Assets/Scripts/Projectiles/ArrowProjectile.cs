using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ArrowProjectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 5f;

    private float damage;
    private float knockbackForce;
    private float knockbackDuration;
    private Transform attackerTransform;
    private GameObject sourcePrefab;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        CancelInvoke(nameof(ReturnToPool));
        Invoke(nameof(ReturnToPool), lifetime);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(ReturnToPool));
        rb.linearVelocity = Vector2.zero;
    }

    public void Initialize(float damage, Transform attacker, GameObject prefab, float knockbackForce = 0f, float knockbackDuration = 0.15f)
    {
        this.damage = damage;
        this.knockbackForce = knockbackForce;
        this.knockbackDuration = knockbackDuration;
        attackerTransform = attacker;
        sourcePrefab = prefab;
    }

    private void Update()
    {
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (attackerTransform != null && other.gameObject.layer == attackerTransform.gameObject.layer)
            return;

        PlayerCombatHandler playerCombatHandler = other.GetComponentInParent<PlayerCombatHandler>();
        if (playerCombatHandler != null && playerCombatHandler.IsAttacking && playerCombatHandler.CurrentAttack == AttackType.Light)
        {
            playerCombatHandler.NotifyProjectileParried();
            ReturnToPool();
            return;
        }

        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable != null)
        {
            if (damageable.TakeDamage(damage, attackerTransform) && knockbackForce > 0f)
            {
                Knockback knockback = other.GetComponentInParent<Knockback>();
                if (knockback != null)
                {
                    Vector2 direction = rb.linearVelocity.sqrMagnitude > 0.0001f ? rb.linearVelocity.normalized : Vector2.right;
                    knockback.ApplyKnockback(direction, knockbackForce, knockbackDuration);
                }
            }

            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        if (ArrowPool.Instance != null && sourcePrefab != null)
            ArrowPool.Instance.Release(sourcePrefab, gameObject);
        else
            Destroy(gameObject);
    }
}
