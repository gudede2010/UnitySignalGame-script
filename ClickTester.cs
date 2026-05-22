using UnityEngine;

public class ClickTester : MonoBehaviour
{
    private GridManager gridManager;
    private LevelManager levelManager;
    private UIManager uiManager;

    void Start()
    {
        gridManager = GetComponent<GridManager>();
        levelManager = GetComponent<LevelManager>();
        uiManager = FindObjectOfType<UIManager>();
    }

    void Update()
    {
        // 左键放置塔
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Input.mousePosition;
            Vector2Int gridPos = gridManager.ScreenToGrid(mousePos);
            if (gridPos.x >= 0 && gridPos.y >= 0)
            {
                bool success = levelManager.TryPlaceTower(gridPos);
                if (success)
                {
                    uiManager?.StopGhost();   // 仅成功时关闭虚影
                }
                else
                {
                    // 可选：显示短暂提示（如“无法放置”）
                    levelManager.ClearHoldingTower();
                    uiManager?.StopGhost();
                }
            }
        }

        // 右键取消手持并隐藏虚影
        if (Input.GetMouseButtonDown(1))
        {
            if (levelManager != null && levelManager.GetHoldingRange() > 0)
            {
                levelManager.ClearHoldingTower();
                uiManager?.StopGhost();
            }
        }

        // Esc 暂停（已有 PauseGame 内部状态变化会触发 UIManager 隐藏虚影）
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (levelManager != null)
            {
                levelManager.PauseGame();
            }
        }
    }

    // 拖拽放置（由 UIManager 调用）
    public void TryPlaceAtScreenPos(Vector2 screenPos, int towerRange)
    {
        Vector2Int gridPos = gridManager.ScreenToGrid(screenPos);
        if (gridPos.x >= 0 && gridPos.y >= 0)
        {
            levelManager.SetHoldingTower(towerRange);
            bool success = levelManager.TryPlaceTower(gridPos);
            if (!success)
                levelManager.ClearHoldingTower();
            // 无论成败，拖拽结束都隐藏虚影（已在 UIManager 中调用 StopGhost）
        }
    }
}