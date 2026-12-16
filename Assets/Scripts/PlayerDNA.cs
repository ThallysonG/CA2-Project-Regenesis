using UnityEngine;

public class PlayerDNA : MonoBehaviour
{
    public int currentDNA = 0;
    public int requiredDNA = 3;

    public float upgradedJumpForce = 15f;
    public float upgradedMoveSpeed = 9f;
    public int upgradedDamage = 2;

    private PlayerController playerController;
    private PlayerCombat playerCombat;

    void Start()
    {
        playerController = GetComponent<PlayerController>();
        playerCombat = GetComponent<PlayerCombat>();
    }

    public void CollectDNA()
    {
        currentDNA++;

        Debug.Log("DNA: " + currentDNA + "/" + requiredDNA);

        if (currentDNA == requiredDNA)
        {
            UnlockAbility();
        }
    }

    void UnlockAbility()
    {
        playerController.jumpForce = upgradedJumpForce;
        playerController.moveSpeed = upgradedMoveSpeed;
        playerCombat.damage = upgradedDamage;

        Debug.Log("GENETIC EVOLUTION UNLOCKED!");
    }
}