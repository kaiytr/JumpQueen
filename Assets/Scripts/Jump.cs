using UnityEngine;

public class JumpKingController2D : MonoBehaviour
{
    [Header("Jump Settings")]
    public float maxChargeTime = 1.2f;
    public float jumpPower = 18f;
    public float verticalWeight = 1.6f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.1f;

    private Rigidbody2D rb;

    private float chargeTime;
    private bool isCharging;
    private bool isGrounded;
    private bool isJumping;

    private Vector2 jumpDir;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        CheckGround();

        
        if (isGrounded && isJumping)
        {
            isJumping = false;
        }

        if (isGrounded && !isJumping)
        {
            AimDirection();
            HandleCharge();
        }
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    void AimDirection()
    {
        float x = Input.GetAxisRaw("Horizontal");
        jumpDir = new Vector2(x, verticalWeight).normalized;

        if (jumpDir == Vector2.zero)
            jumpDir = Vector2.up;
    }

    void HandleCharge()
    {
        
        if (!isJumping && Input.GetMouseButtonDown(0))
        {
            isCharging = true;
            chargeTime = 0f;
        }

        
        if (Input.GetMouseButton(0) && isCharging)
        {
            chargeTime += Time.deltaTime;
            chargeTime = Mathf.Clamp(chargeTime, 0, maxChargeTime);
        }

        
        if (Input.GetMouseButtonUp(0) && isCharging)
        {
            Jump();
            isCharging = false;
        }
    }

    void Jump()
    {
        isJumping = true;

        float powerRatio = chargeTime / maxChargeTime;
        Vector2 force = jumpDir * jumpPower * powerRatio;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(force, ForceMode2D.Impulse);
    }

    
    void OnDrawGizmos()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
