using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif
// Sets the script to be executed later than all default scripts
// This is helpful for UI, since other things may need to be initialized before setting the UI
[DefaultExecutionOrder(1000)]
public class MenuUIHandler : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField nameInput;
    public TextMeshProUGUI lastScoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Show last score from previous session if any
        if (DataManager.Instance != null)
        {
            var dm = DataManager.Instance;
            if (!string.IsNullOrEmpty(dm.LastPlayer) || dm.LastScore > 0)
                lastScoreText.text = "{dm.LastScore} by {dm.LastPlayer}";
            else
                lastScoreText.text = "0";
        } 
    }

    public void StartGame()
    {
        var dm = DataManager.Instance;
        if (dm != null) dm.PlayerName = nameInput.text.Trim();
            SceneManager.LoadScene(1);
    }

    public void Acknowledgments()
    {
        SceneManager.LoadScene(2);
    }

    public void Exit()
    {
        DataManager.Instance.SaveNameandScore();
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit(); // original code to quit Unity player
#endif
    }
}
