using UnityEngine;
using TMPro;

public class ExtractionSign : MonoBehaviour
{
    public TMP_Text signText;

    private PlayerDNA playerDNA;

    void Start()
    {
        playerDNA = FindFirstObjectByType<PlayerDNA>();
    }

    void Update()
    {
        if (playerDNA == null || signText == null)
            return;

        if (playerDNA.currentDNA >= playerDNA.requiredDNA)
        {
            signText.text = "EXTRACTION READY\n↓";
            signText.color = Color.green;
        }
        else
        {
            signText.text = "EXTRACTION LOCKED\nDNA: " +
                playerDNA.currentDNA + "/" +
                playerDNA.requiredDNA;

            signText.color = Color.red;
        }
    }
}