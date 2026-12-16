using UnityEngine;

public class DNACollectible : MonoBehaviour
{
    private PlayerDNA playerDNA;
    private bool collected = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerDNA player =
            other.GetComponentInParent<PlayerDNA>();

        if (player != null)
        {
            playerDNA = player;

            Debug.Log("Player near DNA. Press E.");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        PlayerDNA player =
            other.GetComponentInParent<PlayerDNA>();

        if (player != null && player == playerDNA)
        {
            playerDNA = null;

            Debug.Log("Player left DNA area.");
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        if (playerDNA != null &&
            !collected &&
            Input.GetKeyDown(KeyCode.E))
        {
            collected = true;

            playerDNA.CollectDNA();

            // DNA collection sound
            AudioManager.Instance?.PlayDNACollect();

            Debug.Log("DNA absorbed successfully!");

            Destroy(gameObject);
        }
    }
}