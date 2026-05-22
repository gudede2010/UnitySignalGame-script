using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    public GameObject defaultPausePanel;   // PausePanel（内置关卡）
    public GameObject customPausePanel;    // PauseEditorPanel（自定义关卡）
    public Button backButton;              // 左上角的返回按钮

    private LevelManager levelManager;

    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
        Resume();
        BindDefaultButtons();
        BindCustomButtons();
        
        if (backButton != null)
            backButton.onClick.AddListener(OnBackButtonClick);
    }

    void UpdatePanelsVisibility()
    {
        bool isCustom = levelManager != null && levelManager.isCustomLevel;
        if (defaultPausePanel) defaultPausePanel.SetActive(!isCustom);
        if (customPausePanel) customPausePanel.SetActive(isCustom);
    }

    void BindDefaultButtons()
    {
        if (defaultPausePanel == null) return;
        var resumeBtn = defaultPausePanel.transform.Find("ResumeButton")?.GetComponent<Button>();
        var restartBtn = defaultPausePanel.transform.Find("RestartButton")?.GetComponent<Button>();
        var menuBtn = defaultPausePanel.transform.Find("MenuButton")?.GetComponent<Button>();
        var quitBtn = defaultPausePanel.transform.Find("QuitButton")?.GetComponent<Button>();

        if (resumeBtn) resumeBtn.onClick.AddListener(Resume);
        if (restartBtn) restartBtn.onClick.AddListener(Restart);
        if (menuBtn) menuBtn.onClick.AddListener(GoToLevelSelect);
        if (quitBtn) quitBtn.onClick.AddListener(QuitToStart);
    }

    void BindCustomButtons()
    {
        if (customPausePanel == null) return;
        var resumeBtn = customPausePanel.transform.Find("ResumeButton")?.GetComponent<Button>();
        var restartBtn = customPausePanel.transform.Find("RestartButton")?.GetComponent<Button>();
        var editorBtn = customPausePanel.transform.Find("EditorButton")?.GetComponent<Button>();
        var quitBtn = defaultPausePanel.transform.Find("QuitButton")?.GetComponent<Button>();

        if (resumeBtn) resumeBtn.onClick.AddListener(Resume);
        if (restartBtn) restartBtn.onClick.AddListener(Restart);
        if (editorBtn) editorBtn.onClick.AddListener(GoToEditor);
        if (quitBtn) quitBtn.onClick.AddListener(QuitToStart);
    }

    void OnBackButtonClick()
    {
        if (levelManager.GameStatus == "playing")
        {
            levelManager.PauseGame();
            UpdatePanelsVisibility();
            Time.timeScale = 0f;
        }
        else if (levelManager.GameStatus == "paused")
        {
            Resume();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (levelManager.GameStatus == "playing")
            {
                levelManager.PauseGame();
                UpdatePanelsVisibility();
                Time.timeScale = 0f;
            }
            else if (levelManager.GameStatus == "paused")
            {
                Resume();
            }
        }
    }

    void Resume()
    {
        levelManager.ResumeGame();
        if (defaultPausePanel) defaultPausePanel.SetActive(false);
        if (customPausePanel) customPausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Restart()
    {
        Time.timeScale = 1f;
        levelManager.RestartLevel();
        if (defaultPausePanel) defaultPausePanel.SetActive(false);
        if (customPausePanel) customPausePanel.SetActive(false);
    }

    void GoToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelectScene");
    }

    void GoToEditor()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("EditorScene");
    }

    void QuitToStart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }
}