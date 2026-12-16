using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float chaseSpeed = 4f;
    public float patrolDistance = 2f;
    public float chaseRange = 12f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Transform player;
    private PlayerDNA playerDNA;

    private float startX;
    private int direction = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        startX = transform.position.x;

        playerDNA = FindFirstObjectByType<PlayerDNA>();

        if (playerDNA != null)
        {
            player = playerDNA.transform;
        }
    }

    void FixedUpdate()
    {
        if (player != null &&
            playerDNA.currentDNA >= playerDNA.requiredDNA &&
            Vector2.Distance(transform.position, player.position)
            <= chaseRange)
        {
            Chase();
        }
        else
        {
            Patrol();
        }

        spriteRenderer.flipX = direction < 0;
    }

    void Patrol()
    {
        if (transform.position.x >= startX + patrolDistance)
        {
            direction = -1;
        }
        else if (transform.position.x <= startX - patrolDistance)
        {
            direction = 1;
        }

        rb.linearVelocity = new Vector2(
            direction * moveSpeed,
            rb.linearVelocity.y
        );
    }

    void Chase()
    {
        direction = player.position.x > transform.position.x
            ? 1 : -1;

        rb.linearVelocity = new Vector2(
            direction * chaseSpeed,
            rb.linearVelocity.y
        );
    }
}