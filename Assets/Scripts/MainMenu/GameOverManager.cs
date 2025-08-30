using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject restartScreen;  // Assign your RestartScreen UI in inspector

    private bool isGameOver = false;

    // Call this method from your player health or death logic
    public void GameOver()
    {
        if (isGameOver) return; // Avoid multiple triggers
        isGameOver = true;

        // Show the restart UI
        restartScreen.SetActive(true);

        // Optionally, pause the game
        Time.timeScale = 0f;
    }

    // This method is linked to the Restart button
    public void RestartGame()
    {
        // Resume time scale
        Time.timeScale = 1f;

        // Reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
