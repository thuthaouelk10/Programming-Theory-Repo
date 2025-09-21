using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainUIHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI sheepText;
    [SerializeField] private TextMeshProUGUI wolvesText;
    [SerializeField] private TextMeshProUGUI livesText;

    void Update()
    {
        var mm = MainManager.Instance;
        if (mm == null) return; // Safety check
        sheepText.text = $"Sheep: {mm.SheepCount}";
        wolvesText.text = $"Wolves: {mm.WolfCount}";
        livesText.text = $"Lives: {mm.Lives}";
    }

    public void BacktoMenu()
    {
        DataManager.Instance?.SetNewLastScore(MainManager.Instance?.Score ?? 0);
        SceneManager.LoadScene(0);
    }
}
