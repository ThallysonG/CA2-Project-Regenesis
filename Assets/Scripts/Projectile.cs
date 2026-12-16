using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 12f;
    public float lifeTime = 3f;
    public int damage = 1;

    private float direction = 1f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetDirection(float newDirection)
    {
        direction = newDirection;

        spriteRenderer.flipX = direction < 0;

        rb.linearVelocity = new Vector2(
            speed * direction, 0f
        );
    }

    void Start()
    {
        rb.linearVelocity = new Vector2(
            speed * direction, 0f
        );

        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        if (other.GetComponentInParent<PlayerHealth>() != null)
            return;

        // Detect enemies, including trigger colliders
        EnemyHealth enemy =
            other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            hasHit = true;

            enemy.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        // Ignore other trigger colliders
        if (other.isTrigger)
            return;

        Destroy(gameObject);
    }
}