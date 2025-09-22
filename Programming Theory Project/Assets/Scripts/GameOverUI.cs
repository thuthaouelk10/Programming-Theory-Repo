using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TextMeshProUGUI finalScoreText;

    public void Show(int score)
    {
        if (finalScoreText != null)
            finalScoreText.text = $"Final Score: {score}";
        gameOverPanel?.SetActive(true);
        Time.timeScale = 0f; // Pause the game
    }

    public void Hide()
    {
        gameOverPanel?.SetActive(false);
        Time.timeScale = 1f; // Resume the game
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Ensure time scale is reset
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
