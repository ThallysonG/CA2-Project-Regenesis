using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public bool gameEnded = false;

    [Header("UI Panels")]
    public GameObject victoryPanel;
    public GameObject gameOverPanel;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        victoryPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    public void WinGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        victoryPanel.SetActive(true);

        Debug.Log("MISSION COMPLETE!");
        AudioManager.Instance?.PlayMissionComplete();

        Time.timeScale = 0f;
    }

    public void LoseGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        gameOverPanel.SetActive(true);

        Debug.Log("GAME OVER!");
        AudioManager.Instance?.PlayMissionFailed();

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}