using UnityEngine;

public class MainManager : MonoBehaviour
{
    public static MainManager Instance { get; private set; }
    [SerializeField] int startingLives = 3;
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int SheepCount { get; private set; }
    public int WolfCount { get; private set; }
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Lives = startingLives; // init here if per-scene
        SheepCount = 0;
        WolfCount = 0;
    }

    //Only these methods can modify the game state
    public void AddScore(int amount)   => Score += amount;
    public void AddSheep() => SheepCount++;
    public void AddWolf() => WolfCount++;
    public void LoseLife(int amount)
    {
        Lives -= amount;
        if (Lives <= 0)
        {
            Lives = 0;
            // Handle game over logic here
            Debug.Log("Game Over!");
            GameOver();
        }
    }
    void GameOver()
    {
        // Implement game over logic, e.g., stop spawning targets, show game over UI, etc.
        Debug.Log("Game Over! Final Score: " + Score);
        DataManager.Instance?.SetNewLastScore(Score);
    }
}
