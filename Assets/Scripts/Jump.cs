using UnityEngine;

public class JumpKingController2D : MonoBehaviour
{
    public float maxChargeTime = 1.2f;
    public float jumpPower = 18f;
    public Transform groundCheck;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float chargeTime;
    private bool isCharging;
    private bool isGrounded;
    private Vector2 jumpDir;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        CheckGround();

        if (isGrounded)
        {
            AimDirection();
            HandleCharge();
        }
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            0.1f,
            groundLayer
        );
    }

    void AimDirection()
    {
        float x = Input.GetAxis("Horizontal");
        jumpDir = new Vector2(x, 1f).normalized;

        if (jumpDir == Vector2.zero)
            jumpDir = Vector2.up;
    }

    void HandleCharge()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isCharging = true;
            chargeTime = 0f;
        }

        if (Input.GetKey(KeyCode.Space) && isCharging)
        {
            chargeTime += Time.deltaTime;
            chargeTime = Mathf.Clamp(chargeTime, 0, maxChargeTime);
        }

        if (Input.GetKeyUp(KeyCode.Space) && isCharging)
        {
            Jump();
            isCharging = false;
        }
    }

    void Jump()
    {
        float powerRatio = chargeTime / maxChargeTime;
        Vector2 force = jumpDir * jumpPower * powerRatio;

        rb.velocity = Vector2.zero; // 점프 일관성 확보
        rb.AddForce(force, ForceMode2D.Impulse);
    }
}
