using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class StartMenu : MonoBehaviour
{
    [Header("Main Buttons")]
    public Button startButton;
    public Button exitButton;
    public Button editorButton;
    public Button loadLevelButton;

    [Header("Load Level Popup")]
    public GameObject loadPopupPanel;
    public TMP_InputField codeInputField;
    public Button confirmLoadButton;
    public Button cancelLoadButton;
    public StoryManager storyManager;

    void Start()
    {
        startButton.onClick.AddListener(OnStartClicked);
        exitButton.onClick.AddListener(() => Application.Quit());
        editorButton.onClick.AddListener(() => SceneManager.LoadScene("EditorScene"));
        loadLevelButton.onClick.AddListener(ShowLoadPopup);

        confirmLoadButton.onClick.AddListener(OnConfirmLoad);
        cancelLoadButton.onClick.AddListener(HideLoadPopup);

        loadPopupPanel.SetActive(false);
    }
    void OnStartClicked()
    {
        if (storyManager != null)
            storyManager.StartStory();
        else
            SceneManager.LoadScene("LevelSelectScene"); // 如果没有剧情管理器，直接跳转
    }
    void ShowLoadPopup()
    {
        codeInputField.text = "";
        loadPopupPanel.SetActive(true);
    }

    void HideLoadPopup()
    {
        loadPopupPanel.SetActive(false);
    }

    void OnConfirmLoad()
    {
        string code = codeInputField.text.Trim();
        if (string.IsNullOrEmpty(code))
        {
            Debug.LogWarning("Please enter a level code.");
            return;
        }

        if (CurrentLevelData.LoadFromCode(code, isCustom: true))
            SceneManager.LoadScene("GameScene");
        else
            Debug.LogError("Invalid level code!");

        HideLoadPopup();
    }
}