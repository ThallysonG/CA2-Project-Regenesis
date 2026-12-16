using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 9;
    public int currentHealth;

    public float damageCooldown = 1f;

    private float nextDamageTime;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (Time.time < nextDamageTime)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        nextDamageTime = Time.time + damageCooldown;

        // Player damage sound
        AudioManager.Instance?.PlayPlayerDamage();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        currentHealth = 0;

        GameManager.Instance?.LoseGame();
    }
}