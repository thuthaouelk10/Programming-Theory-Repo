using UnityEngine;

public class MainManager : MonoBehaviour
{
    public static MainManager Instance { get; private set; }
    [SerializeField] int startingLives = 3;
    [SerializeField] GameOverUI gameOverUI; // Reference to GameOverUI
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int SheepCount { get; private set; }
    public int WolfCount { get; private set; }
    public bool IsGameOver { get; private set; }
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
        IsGameOver = false;
    }

    //Only these methods can modify the game state
    public void AddSheep(int amount)   => SheepCount += amount;
    public void AddWolf() => WolfCount++;
    public void LoseLife(int amount)
    {
        if (IsGameOver) return;
        Lives -= amount;
        if (Lives <= 0)
        {
            Lives = 0;
            GameOver();
        }
    }
    void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        DataManager.Instance?.SetNewLastScore(SheepCount);

        //stop spawrning
        var spawner = FindAnyObjectByType<SpawnManager>();
        if (spawner) spawner.enabled = false;

        //show game over UI
        gameOverUI?.Show(SheepCount);
    }
}
