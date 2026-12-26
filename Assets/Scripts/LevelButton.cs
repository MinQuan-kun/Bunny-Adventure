using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public int levelReq;
    public string levelName;

    void Start()
    {
        var button = GetComponent<Button>();
        button.interactable = levelReq <= PlayerPrefs.GetInt("LevelReached", 1);
        var text = GetComponentInChildren<TextMeshProUGUI>();
        string key = "BestCarrots." + levelReq;
        string detail = !button.interactable ? "LOCKED" :
            PlayerPrefs.HasKey(key) ? "BEST  " + PlayerPrefs.GetInt(key) : "PLAY";
        text.text = $"Level {levelReq}\n<size=50%>{detail}</size>";
    }

    public void LoadLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelName);
    }
}
