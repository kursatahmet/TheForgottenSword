using System.Collections;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Player Component References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer playerSprite;
    [SerializeField] private Knockback knockback;
    [SerializeField] private Transform attackPivot;

    [Header("Player Settings")]
    [SerializeField] private float speed;
    [SerializeField] private float jumpingPower;
    [SerializeField] private EffectData jumpEffect;

    [Header("Grounding")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;

    [Header("Dodge Settings")]
    [SerializeField] private float dodgePower = 24f;
    [SerializeField] private float dodgeDuration = 0.2f;
    [SerializeField] private float dodgeCooldown = 1f;
    [SerializeField] private float dodgeStaminaCost = 20f;
    [SerializeField] private EffectData dodgeEffect;

    [Inject] private PlayerStamina playerStamina;

    private bool canDodge = true;
    public bool IsDodging { get; private set; }

    public float Horizontal {get; private set;}

    private void Start()
    {
        if(rb == null) rb = GetComponent<Rigidbody2D>();
        if(playerSprite == null) playerSprite = GetComponent<SpriteRenderer>();
        if(knockback == null) knockback = GetComponent<Knockback>();
    }

    private void FixedUpdate()
    {
        if (IsDodging || (knockback != null && knockback.IsKnockedBack)) return;
        Movement();
    }

    private void Movement()
    {
        rb.linearVelocityX = Horizontal * speed;
        Flip();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Horizontal = context.ReadValue<Vector2>().x;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGround())
        {
            rb.linearVelocityY = jumpingPower;

            if (jumpEffect != null && EffectManager.Instance != null)
                EffectManager.Instance.PlayEffect(jumpEffect, transform.position);
        }
    }

    public void OnDodge(InputAction.CallbackContext context)
    {
        if (!context.performed || !canDodge) return;
        if (playerStamina != null && !playerStamina.TryConsume(dodgeStaminaCost)) return;

        StartCoroutine(PerformDodge());
    }

    private IEnumerator PerformDodge()
    {
        canDodge = false;
        IsDodging = true;
        
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        
        float dodgeDirection = Horizontal != 0 ? Mathf.Sign(Horizontal) : (playerSprite.flipX ? -1 : 1);
        rb.linearVelocity = new Vector2(dodgeDirection * dodgePower, 0f);

        if (dodgeEffect != null && EffectManager.Instance != null)
            EffectManager.Instance.PlayEffect(dodgeEffect, transform.position);

        yield return new WaitForSeconds(dodgeDuration);

        rb.gravityScale = originalGravity;
        rb.linearVelocity = Vector2.zero;
        IsDodging = false;

        yield return new WaitForSeconds(dodgeCooldown);
        canDodge = true;
    }

    private void Flip()
    {
        if (Horizontal > 0.01f)
        {
            playerSprite.flipX = false;
            SetAttackPivotFacing(1f);
        }
        else if (Horizontal < -0.01f)
        {
            playerSprite.flipX = true;
            SetAttackPivotFacing(-1f);
        }
    }

    private void SetAttackPivotFacing(float direction)
    {
        if (attackPivot == null) return;
        Vector3 scale = attackPivot.localScale;
        attackPivot.localScale = new Vector3(direction * Mathf.Abs(scale.x), scale.y, scale.z);
    }

    public bool IsGround()
    {
        return Physics2D.OverlapCapsule(groundCheck.position, new Vector2(1f, 0.1f), CapsuleDirection2D.Horizontal, 0, groundLayer);
    }   
}
