using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();

        if (player != null)
        {
            Debug.Log("Player entered DeathZone!");

            player.currentHealth = 0;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseGame();
            }
            else
            {
                Debug.LogError("GameManager not found!");
            }
        }
    }
}