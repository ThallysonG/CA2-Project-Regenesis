using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 3;

    private bool isDead = false;

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        // Enemy death sound
        AudioManager.Instance?.PlayEnemyDeath();

        Destroy(gameObject);
    }
}