using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelSelectUI : MonoBehaviour
{
    public GameObject buttonPrefab;
    public Transform buttonContainer;
    public Button prevPageButton;
    public Button nextPageButton;
    public Button backButton;

    private int currentPage = 0;
    private int totalPages = 0;
    private const int BUTTONS_PER_PAGE = 10;

    void Start()
    {
        int totalLevels = LevelData.TotalLevels;
        totalPages = Mathf.CeilToInt((float)totalLevels / BUTTONS_PER_PAGE);

        prevPageButton.onClick.AddListener(PrevPage);
        nextPageButton.onClick.AddListener(NextPage);
        backButton.onClick.AddListener(() => SceneManager.LoadScene("StartScene"));

        UpdatePageButtonsState();
        RefreshPage();
    }

    void PrevPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            RefreshPage();
            UpdatePageButtonsState();
        }
    }

    void NextPage()
    {
        if (currentPage < totalPages - 1)
        {
            currentPage++;
            RefreshPage();
            UpdatePageButtonsState();
        }
    }

    void UpdatePageButtonsState()
    {
        prevPageButton.interactable = (currentPage > 0);
        nextPageButton.interactable = (currentPage < totalPages - 1);
    }

    void RefreshPage()
    {
        foreach (Transform child in buttonContainer)
            Destroy(child.gameObject);

        int startIdx = currentPage * BUTTONS_PER_PAGE;
        int endIdx = Mathf.Min(startIdx + BUTTONS_PER_PAGE, LevelData.TotalLevels);

        for (int i = startIdx; i < endIdx; i++)
        {
            int levelIndex = i;
            GameObject btnObj = Instantiate(buttonPrefab, buttonContainer);
            TextMeshProUGUI text = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null) text.text = $"Level {levelIndex + 1}";
            Button btn = btnObj.GetComponent<Button>();
            btn.onClick.AddListener(() => {
                LevelLoader.selectedLevel = levelIndex;
                CurrentLevelData.LoadBuiltin(levelIndex);
                SceneManager.LoadScene("GameScene");
            });
        }
    }
}