using System.IO;
using UnityEngine;
public class DataManager : MonoBehaviour
{
    public static DataManager Instance;
    public string PlayerName = "";
    public int LastScore = 0;
    public string LastPlayer = "";

    void Awake()
    {
        // if there has already an instance of MainManager, destroy this one
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadNameandScore();
    }

    [System.Serializable]
    class SaveData
    {
        public string lastPlayer;
        public int lastScore;
    }
    public void SaveNameandScore()
    {
        SaveData data = new SaveData();
        data.lastPlayer = LastPlayer;
        data.lastScore = LastScore;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadNameandScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            LastPlayer = data.lastPlayer;
            LastScore = data.lastScore;
        }
    }
    // Call this when the current run ends
    public void SetNewLastScore(int score)
    {
        LastScore = score;
        LastPlayer = string.IsNullOrEmpty(PlayerName) ? "Player" : PlayerName;
        SaveNameandScore();
    }
}
