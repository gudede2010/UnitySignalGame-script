using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverlayUI : MonoBehaviour
{
    public GameObject defaultOverlayPanel;   // GameOverlayPanel（内置关卡）
    public GameObject customOverlayPanel;    // GameOverlayEditorPanel（自定义关卡）

    private LevelManager levelManager;

    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
            levelManager.onGameStatusChanged += OnGameStatusChanged;

        BindDefaultButtons();
        BindCustomButtons();

        if (defaultOverlayPanel) defaultOverlayPanel.SetActive(false);
        if (customOverlayPanel) customOverlayPanel.SetActive(false);
    }

    void BindDefaultButtons()
    {
        if (defaultOverlayPanel == null) return;
        var restartBtn = defaultOverlayPanel.transform.Find("RestartButton")?.GetComponent<Button>();
        var nextBtn = defaultOverlayPanel.transform.Find("NextButton")?.GetComponent<Button>();
        var menuBtn = defaultOverlayPanel.transform.Find("MenuButton")?.GetComponent<Button>();
        var quitBtn = defaultOverlayPanel.transform.Find("QuitButton")?.GetComponent<Button>();

        if (restartBtn) restartBtn.onClick.AddListener(Restart);
        if (nextBtn) nextBtn.onClick.AddListener(NextLevel);
        if (menuBtn) menuBtn.onClick.AddListener(GoToLevelSelect);
        if (quitBtn) quitBtn.onClick.AddListener(QuitToStart);
    }

    void BindCustomButtons()
    {
        if (customOverlayPanel == null) return;
        var restartBtn = customOverlayPanel.transform.Find("RestartButton")?.GetComponent<Button>();
        var shareBtn = customOverlayPanel.transform.Find("ShareButton")?.GetComponent<Button>();
        var editorBtn = customOverlayPanel.transform.Find("EditorButton")?.GetComponent<Button>();
        var quitBtn = defaultOverlayPanel.transform.Find("QuitButton")?.GetComponent<Button>();

        if (restartBtn) restartBtn.onClick.AddListener(Restart);
        if (shareBtn) shareBtn.onClick.AddListener(SaveCode);
        if (editorBtn) editorBtn.onClick.AddListener(GoToEditor);
        if (quitBtn) quitBtn.onClick.AddListener(QuitToStart);
    }

    void OnGameStatusChanged(string status)
    {
        bool isCustom = levelManager != null && levelManager.isCustomLevel;
        if (status == "win")
        {

            if (isCustom)
            {
                if (customOverlayPanel) customOverlayPanel.SetActive(true);
                var title = customOverlayPanel?.transform.Find("TitleText")?.GetComponent<TMP_Text>();
                if (title) title.text = "You Win!";
                var shareBtn = customOverlayPanel?.transform.Find("ShareButton")?.GetComponent<Button>();
                if (shareBtn) shareBtn.interactable = true;
            }
            else
            {
                if (defaultOverlayPanel) defaultOverlayPanel.SetActive(true);
                var title = defaultOverlayPanel?.transform.Find("TitleText")?.GetComponent<TMP_Text>();
                if (title) title.text = "You Win!";
                var nextBtn = defaultOverlayPanel?.transform.Find("NextButton")?.GetComponent<Button>();
                if (nextBtn) nextBtn.interactable = LevelLoader.selectedLevel>=0 && LevelLoader.selectedLevel<LevelData.TotalLevels;
            }
            
            if (isCustom && customOverlayPanel)
            {
                var sub = customOverlayPanel.transform.Find("SubtitleText")?.GetComponent<TMP_Text>();
                if (sub) sub.text = "";
            }
            else if (!isCustom && defaultOverlayPanel)
            {
                var sub = defaultOverlayPanel.transform.Find("SubtitleText")?.GetComponent<TMP_Text>();
                if (sub) sub.text = "";
            }
        }
        else if (status == "lose")
        {
            if (isCustom)
            {
                if (customOverlayPanel) customOverlayPanel.SetActive(true);
                var title = customOverlayPanel?.transform.Find("TitleText")?.GetComponent<TMP_Text>();
                if (title) title.text = "You Lose!";
                var shareBtn = customOverlayPanel?.transform.Find("ShareButton")?.GetComponent<Button>();
                if (shareBtn) shareBtn.interactable = false;
            }
            else
            {
                if (defaultOverlayPanel) defaultOverlayPanel.SetActive(true);
                var title = defaultOverlayPanel?.transform.Find("TitleText")?.GetComponent<TMP_Text>();
                if (title) title.text = "You Lose!";
                var nextBtn = defaultOverlayPanel?.transform.Find("NextButton")?.GetComponent<Button>();
                if (nextBtn) nextBtn.interactable = false;
            }

            string subtitle = "";
            if (levelManager.loseReason == LevelManager.LoseReason.Hacker)
                subtitle = "Signal captured by hacker!";
            else if (levelManager.loseReason == LevelManager.LoseReason.NoTower)
                subtitle = "No enough towers left!";

            if (isCustom && customOverlayPanel)
            {
                var sub = customOverlayPanel.transform.Find("SubtitleText")?.GetComponent<TMP_Text>();
                if (sub) sub.text = subtitle;
            }
            else if (!isCustom && defaultOverlayPanel)
            {
                var sub = defaultOverlayPanel.transform.Find("SubtitleText")?.GetComponent<TMP_Text>();
                if (sub) sub.text = subtitle;
            }
        }
        else
        {
            if (defaultOverlayPanel) defaultOverlayPanel.SetActive(false);
            if (customOverlayPanel) customOverlayPanel.SetActive(false);
        }
    }

    void Restart()
    {
        Time.timeScale = 1f;
        levelManager.RestartLevel();
    }

    void NextLevel()
    {
        Time.timeScale = 1f;
        levelManager.NextLevel();
    }

    void GoToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelectScene");
    }

    void GoToEditor()
    {
        if (levelManager != null && levelManager.isCustomLevel
            && CurrentLevelData.InitialPayload != null)
        {
            string code = CurrentLevelData.Encode(CurrentLevelData.InitialPayload);
            if (!string.IsNullOrEmpty(code))
                CurrentLevelData.PendingLevelCode = code;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene("EditorScene");
    }

    void QuitToStart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }

    void SaveCode()
    {
        if (levelManager != null && levelManager.isCustomLevel && levelManager.GameStatus == "win"
            && CurrentLevelData.InitialPayload != null)
        {
            string code = CurrentLevelData.Encode(CurrentLevelData.InitialPayload);
            if (!string.IsNullOrEmpty(code))
            {
                CodeTransfer.pendingCode = code;
                // 加载编辑器场景（注意场景名称必须与 Build Settings 中的一致）
                SceneManager.LoadScene("EditorScene");
            }
        }
    }

    void OnDestroy()
    {
        if (levelManager != null)
            levelManager.onGameStatusChanged -= OnGameStatusChanged;
    }
}