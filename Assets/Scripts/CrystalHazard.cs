using UnityEngine;

public class CrystalHazard : MonoBehaviour
{
    [Header("Hazard Settings")]
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        DamagePlayer(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        DamagePlayer(other);
    }

    void DamagePlayer(Collider2D other)
    {
        if (Time.timeScale == 0f)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}