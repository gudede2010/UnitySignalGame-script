using UnityEngine;
using UnityEngine.UI;

public class UndoButton : MonoBehaviour
{
    private Button button;
    private LevelManager levelManager;

    void Start()
    {
        button = GetComponent<Button>();
        levelManager = FindObjectOfType<LevelManager>();
        button.onClick.AddListener(() => {
            levelManager?.UndoLastTower();
        });
    }

    void Update()
    {
        if (levelManager != null && button != null)
        {
            // 仅在“playing”状态且有撤销历史时启用按钮
            bool canUndo = levelManager.GameStatus == "playing" && levelManager.HasUndoHistory();
            button.interactable = canUndo;
        }
    }
}