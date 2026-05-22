using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GridManagerEditor : MonoBehaviour
{
    [System.Serializable]
    public class TerrainSpriteMapping
    {
        public int terrainValue;
        public Sprite sprite;
    }
    public List<TerrainSpriteMapping> terrainSprites;
    public GameObject cellButtonPrefab;
    public Sprite startPointSprite;

    // UI 按钮数组：10 行 × 15 列
    private Button[,] uiButtons = new Button[10, 15];
    // 实际存储数据：15 行 × 10 列（与游戏一致）
    private int[,] storageData = new int[15, 10];

    // 起点位置（存储坐标）
    private Vector2Int? startPosition = null;

    public System.Action<int, int, int> OnCellClicked; // 参数：UI行, UI列, 存储值

    void Start()
    {
        InitializeGrid();
    }

    void InitializeGrid()
    {
        for (int uiRow = 0; uiRow < 10; uiRow++)
        {
            for (int uiCol = 0; uiCol < 15; uiCol++)
            {
                int r = uiRow, c = uiCol;
                GameObject btnObj = Instantiate(cellButtonPrefab, transform);
                Button btn = btnObj.GetComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    // 转换到存储坐标
                    int storageRow = c;
                    int storageCol = r;
                    int val = storageData[storageRow, storageCol];
                    OnCellClicked?.Invoke(r, c, val);
                });
                uiButtons[r, c] = btn;
                UpdateCellColor(r, c);
            }
        }
    }

    // 设置存储值（传入 UI 坐标）
    public void SetCellValue(int uiRow, int uiCol, int value)
    {
        int storageRow = uiCol;
        int storageCol = uiRow;
        storageData[storageRow, storageCol] = value;
        UpdateCellColor(uiRow, uiCol);
    }

    // 获取存储值（传入 UI 坐标）
    public int GetCellValue(int uiRow, int uiCol)
    {
        int storageRow = uiCol;
        int storageCol = uiRow;
        return storageData[storageRow, storageCol];
    }

    // 直接获取存储数据（15x10）
    public int[,] GetStorageData() => storageData;

    void UpdateCellColor(int uiRow, int uiCol)
    {
        Image img = uiButtons[uiRow, uiCol].image;
        int storageRow = uiCol;
        int storageCol = uiRow;
        int val = storageData[storageRow, storageCol];

        // 检查是否是起点
        if (startPosition.HasValue && startPosition.Value.x == storageRow && startPosition.Value.y == storageCol)
        {
            if (startPointSprite != null)
            {
                img.sprite = startPointSprite;
                img.color = Color.white;
            }
            else
            {
                img.sprite = null;
                img.color = Color.cyan;
            }
            return;
        }

        Sprite sprite = GetSpriteForTerrain(val);
        if (sprite != null)
        {
            img.sprite = sprite;
            img.color = Color.white;
        }
        else
        {
            img.sprite = null;
            img.color = GetColorForTerrain(val);
        }
    }

    Sprite GetSpriteForTerrain(int val)
    {
        foreach (var mapping in terrainSprites)
            if (mapping.terrainValue == val) return mapping.sprite;
        return null;
    }

    Color GetColorForTerrain(int val)
    {
        switch (val)
        {
            case 0: return Color.gray;
            case -1: return Color.blue;
            case -2: return Color.red;
            case 4: return Color.magenta;
            case 5: return new Color(0.8f, 0.2f, 0.2f);
            case 6: return new Color(0.4f, 0.8f, 0.4f);
            case 7: return new Color(0.9f, 0.6f, 0.2f);
            case 8: return Color.cyan;
            case 9: return new Color(1f, 0.6f, 0.6f);
            default: return Color.white;
        }
    }

    // 起点操作（使用 UI 坐标）
    public void SetStartPoint(int uiRow, int uiCol)
    {
        int storageRow = uiCol;
        int storageCol = uiRow;
        // 清除旧起点
        if (startPosition.HasValue)
        {
            int oldRow = startPosition.Value.x;
            int oldCol = startPosition.Value.y;
            int oldUiRow = oldCol;
            int oldUiCol = oldRow;
            UpdateCellColor(oldUiRow, oldUiCol);
        }
        startPosition = new Vector2Int(storageRow, storageCol);
        UpdateCellColor(uiRow, uiCol);
    }

    public void ClearStartPoint()
    {
        if (startPosition.HasValue)
        {
            int oldRow = startPosition.Value.x;
            int oldCol = startPosition.Value.y;
            int oldUiRow = oldCol;
            int oldUiCol = oldRow;
            startPosition = null;
            UpdateCellColor(oldUiRow, oldUiCol);
        }
    }

    // 获取起点位置（存储坐标）
    public Vector2Int? GetStartPoint() => startPosition;
}