using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    [Header("Player Reference")]
    public SpriteRenderer playerSprite;

    [Header("Flashlight Settings")]
    public float horizontalOffset = 0.4f;
    public float verticalOffset = 0.3f;

    void Awake()
    {
        // Prevent this script from controlling the Player
        if (GetComponent<PlayerController>() != null)
        {
            Debug.LogError(
                "FlashlightController must be attached to Flashlight, not Player."
            );

            enabled = false;
            return;
        }

        // Find the player's SpriteRenderer
        if (playerSprite == null && transform.parent != null)
        {
            playerSprite =
                transform.parent.GetComponent<SpriteRenderer>();
        }
    }

    void LateUpdate()
    {
        if (playerSprite == null)
            return;

        bool facingLeft = playerSprite.flipX;

        // Adjust flashlight position
        transform.localPosition = new Vector3(
            facingLeft ? -horizontalOffset : horizontalOffset,
            verticalOffset,
            0f
        );

        // Adjust flashlight rotation
        transform.localRotation = Quaternion.Euler(
            0f,
            0f,
            facingLeft ? 90f : -90f
        );
    }
}