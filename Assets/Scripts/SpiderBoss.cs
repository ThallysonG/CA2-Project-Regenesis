using UnityEngine;

public class SpiderBoss : MonoBehaviour
{
    [Header("Attack Settings")]
    public GameObject fireballPrefab;
    public Transform firePoint;

    public float detectionRange = 12f;
    public float attackInterval = 1.5f;
    public int contactDamage = 2;

    [Header("Sprite Settings")]
    public bool spriteFacesLeft = true;

    private Transform player;
    private SpriteRenderer spriteRenderer;
    private float nextAttackTime;

    void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        spriteRenderer = GetComponent<SpriteRenderer>();

        nextAttackTime = Time.time + attackInterval;
    }

    void Update()
    {
        if (player == null)
            return;

        if (Time.timeScale == 0f)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        FacePlayer();

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange &&
            Time.time >= nextAttackTime)
        {
            ShootFireball();

            nextAttackTime =
                Time.time + attackInterval;
        }
    }

    void FacePlayer()
    {
        bool playerOnLeft =
            player.position.x < transform.position.x;

        spriteRenderer.flipX = spriteFacesLeft
            ? !playerOnLeft
            : playerOnLeft;
    }

    void ShootFireball()
    {
        if (fireballPrefab == null || firePoint == null)
        {
            Debug.LogWarning(
                "Boss fireball not configured."
            );

            return;
        }

        float direction =
            player.position.x < transform.position.x
            ? -1f : 1f;

        Vector3 spawnPosition = firePoint.position;

        spawnPosition.x = transform.position.x +
            Mathf.Abs(
                firePoint.position.x -
                transform.position.x
            ) * direction;

        Vector2 fireDirection =
            ((Vector2)player.position -
             (Vector2)spawnPosition).normalized;

        GameObject fireball = Instantiate(
            fireballPrefab,
            spawnPosition,
            Quaternion.identity
        );

        BossFireball projectile =
            fireball.GetComponent<BossFireball>();

        if (projectile != null)
        {
            projectile.SetDirection(fireDirection);
        }
        else
        {
            Debug.LogError(
                "BossFireball script missing."
            );

            Destroy(fireball);
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        DamagePlayer(collision.collider);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        DamagePlayer(other);
    }

    void DamagePlayer(Collider2D other)
    {
        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(contactDamage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );
    }
}