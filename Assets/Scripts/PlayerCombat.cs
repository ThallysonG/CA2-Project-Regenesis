using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 0.4f;
    public int damage = 1;

    private float nextFireTime;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(KeyCode.F) &&
            Time.time >= nextFireTime)
        {
            Shoot();

            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        float direction = spriteRenderer.flipX ? -1f : 1f;

        Vector3 spawnPosition = firePoint.position;

        spawnPosition.x = transform.position.x +
            Mathf.Abs(firePoint.position.x -
            transform.position.x) * direction;

        GameObject bullet = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        Projectile projectile = bullet.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.damage = damage;
            projectile.SetDirection(direction);
        }

        // Shooting animation
        animator.SetTrigger("Shoot");

        // Shooting sound
        AudioManager.Instance?.PlayShoot();
    }
}