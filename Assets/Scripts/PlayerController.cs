using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private float moveInput;
    private bool isGrounded;
    private bool jumpRequested;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // Configure player physics
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.simulated = true;

        // Allow movement and prevent rotation
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // Reset rotation
        rb.rotation = 0f;
        rb.angularVelocity = 0f;

        // Improve collision detection
        rb.collisionDetectionMode =
            CollisionDetectionMode2D.Continuous;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        // Horizontal movement
        moveInput = Input.GetAxisRaw("Horizontal");

        // Ground detection
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            ) != null;
        }

        // Jump input
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpRequested = true;
        }

        // Character direction
        if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
        }

        // Animation parameters
        if (animator != null)
        {
            animator.SetFloat(
                "Speed",
                Mathf.Abs(moveInput)
            );

            animator.SetBool(
                "IsGrounded",
                isGrounded
            );
        }
    }

    void FixedUpdate()
    {
        // Prevent unwanted rotation
        rb.angularVelocity = 0f;
        rb.rotation = 0f;

        // Horizontal movement
        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            rb.linearVelocity.y
        );

        // Apply jump
        if (jumpRequested)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            jumpRequested = false;

            // Jump sound
            AudioManager.Instance?.PlayJump();
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }
    }
}