using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public GameObject startMainMenu;
    public GameObject levelSelect;


    private void Awake()
    {
        EnsureLevelSelectComplete();

        if (Application.platform == RuntimePlatform.WebGLPlayer)
            startMainMenu.transform.Find("Quit Button").gameObject.SetActive(false);
    }

    public void StartGame(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void GoToLevelSelect()
    {
        guidePanel.SetActive(false);
        startMainMenu.SetActive(false);
        levelSelect.SetActive(true);
    }

    public void BackToMainMenu()
    {
        if (levelSelect != null) levelSelect.SetActive(false);
        if (guidePanel != null) guidePanel.SetActive(false);
        if (startMainMenu != null) startMainMenu.SetActive(true);
    }

    public void OpenGuide()
    {
        if (startMainMenu != null) startMainMenu.SetActive(false);
        if (levelSelect != null) levelSelect.SetActive(false);
        RefreshInstructions();
        guidePanel.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Đã thoát game!");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void EnsureLevelSelectComplete()
    {
        var third = levelSelect.transform.Find("Level3");
        var fourth = Instantiate(third.gameObject, levelSelect.transform);
        fourth.name = "Level4";
        for (int i = 1; i <= 4; i++)
        {
            var item = levelSelect.transform.Find("Level" + i);
            var level = item.GetComponent<LevelButton>() ?? item.gameObject.AddComponent<LevelButton>();
            level.levelReq = i;
            level.levelName = i == 1 ? "GameScene" : "Level" + i;
            var button = item.GetComponent<UnityEngine.UI.Button>();
            button.onClick = new UnityEngine.UI.Button.ButtonClickedEvent();
            button.onClick.AddListener(level.LoadLevel);
            var rect = (RectTransform)item;
            rect.anchoredPosition = new Vector2(i % 2 == 1 ? -255 : 255, i <= 2 ? 110 : -80);
            rect.sizeDelta = new Vector2(460, 160);
        }

        var back = Instantiate(startMainMenu.transform.Find("Quit Button"), levelSelect.transform);
        back.gameObject.SetActive(true);
        back.name = "BackButton";
        back.GetComponentInChildren<TextMeshProUGUI>().text = "Back";
        var backButton = back.GetComponent<UnityEngine.UI.Button>();
        backButton.onClick = new UnityEngine.UI.Button.ButtonClickedEvent();
        backButton.onClick.AddListener(BackToMainMenu);
        ((RectTransform)back).anchoredPosition = new Vector2(0, -290);
    }

    [Header("How to play")]
    [SerializeField] private GameObject guidePanel;
    [SerializeField] private TextMeshProUGUI moveText, jumpText, pauseText;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && (guidePanel.activeSelf || levelSelect.activeSelf))
            BackToMainMenu();
    }

    private void RefreshInstructions()
    {
        bool touch = MobileControlsUI.UsesTouch;
        moveText.text = touch
            ? "Hold the left or right button.\nCollect carrots for points."
            : "Use A / D or the arrow keys.\nCollect carrots for points.";
        jumpText.text = touch
            ? "Hold JUMP to go higher.\nTap again for a double jump.\nLand on enemies to beat them."
            : "Hold Space, W or Up to jump.\nPress again for a double jump.\nLand on enemies to beat them.";
        pauseText.text = touch ? "Tap II to pause." : "Press Esc to pause.";
    }
}
