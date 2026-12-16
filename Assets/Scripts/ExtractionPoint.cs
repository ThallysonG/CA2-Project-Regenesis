using UnityEngine;

public class ExtractionPoint : MonoBehaviour
{
    [Header("Portal Settings")]
    public GameObject portalVisual;
    public float activationDistance = 6f;
    public float extractionDistance = 0.8f;
    public float openingTime = 2f;

    private PlayerDNA playerDNA;
    private bool portalActivated = false;
    private bool missionCompleted = false;
    private float activationTime;

    void Start()
    {
        playerDNA = FindFirstObjectByType<PlayerDNA>();

        if (portalVisual != null)
        {
            portalVisual.SetActive(false);
        }
    }

    void Update()
    {
        if (playerDNA == null || portalVisual == null)
            return;

        if (missionCompleted)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (Time.timeScale == 0f)
            return;

        float distance = Vector2.Distance(
            transform.position,
            playerDNA.transform.position
        );

        bool hasAllDNA =
            playerDNA.currentDNA >= playerDNA.requiredDNA;
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("PORTAL DEBUG" +
                " | DNA: " + playerDNA.currentDNA +
                " | Required DNA: " + playerDNA.requiredDNA +
                " | Distance: " + distance +
                " | Has All DNA: " + hasAllDNA +
                " | Portal Activated: " + portalActivated +
                " | Portal Visible: " + portalVisual.activeInHierarchy);
        }

        // Activate portal when the player approaches
        if (hasAllDNA &&
            distance <= activationDistance &&
            !portalActivated)
        {
            ActivatePortal();
        }

        // Complete mission after the portal opens
        if (portalActivated &&
            hasAllDNA &&
            distance <= extractionDistance &&
            Time.time >= activationTime + openingTime)
        {
            CompleteMission();
        }
    }

    void ActivatePortal()
    {
        portalActivated = true;
        activationTime = Time.time;

        portalVisual.SetActive(true);

        Debug.Log("EXTRACTION PORTAL ACTIVATED!");
    }

    void CompleteMission()
    {
        if (GameManager.Instance == null)
            return;

        missionCompleted = true;

        Debug.Log("MISSION COMPLETE!");

        GameManager.Instance.WinGame();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            activationDistance
        );

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            transform.position,
            extractionDistance
        );
    }
}