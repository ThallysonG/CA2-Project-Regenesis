using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("Player References")]
    public PlayerHealth playerHealth;
    public PlayerDNA playerDNA;

    [Header("UI References")]
    public Slider healthBar;
    public TMP_Text dnaText;
    public TMP_Text missionText;

    void Start()
    {
        healthBar.maxValue = playerHealth.maxHealth;
    }

    void Update()
    {
        UpdateHealth();
        UpdateDNA();
        UpdateMission();
    }

    void UpdateHealth()
    {
        healthBar.value = playerHealth.currentHealth;
    }

    void UpdateDNA()
    {
        dnaText.text = "DNA: " +
            playerDNA.currentDNA + "/" +
            playerDNA.requiredDNA;
    }

    void UpdateMission()
    {
        int remainingDNA = playerDNA.requiredDNA -
                           playerDNA.currentDNA;

        if (remainingDNA > 0)
        {
            missionText.text =
                "MISSION: COLLECT " +
                remainingDNA + " DNA " +
                (remainingDNA == 1 ? "SAMPLE" : "SAMPLES");
        }
        else
        {
            missionText.text =
                "GENETIC EVOLUTION - FIND THE EXIT";
        }
    }
}