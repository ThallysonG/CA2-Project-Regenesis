using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossFireball : MonoBehaviour
{
    [Header("Fireball Settings")]
    public float speed = 7f;
    public float lifeTime = 5f;
    public int damage = 1;

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private bool launched;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0f;
        rb.simulated = true;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);

        if (!launched)
        {
            Debug.LogWarning(
                "Fireball was created without a direction."
            );
        }
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;

        launched = true;

        float angle = Mathf.Atan2(
            moveDirection.y,
            moveDirection.x
        ) * Mathf.Rad2Deg;

        rb.rotation = angle;

        rb.linearVelocity = moveDirection * speed;
    }

    void FixedUpdate()
    {
        if (launched)
        {
            rb.linearVelocity = moveDirection * speed;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player != null)
        {
            hasHit = true;

            player.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        // Ignore enemies and the boss
        if (other.GetComponentInParent<EnemyHealth>() != null)
            return;

        if (other.isTrigger)
            return;

        // Destroy when touching terrain
        if (other.gameObject.layer ==
            LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}