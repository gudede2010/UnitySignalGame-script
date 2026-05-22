// EditorState.cs
using UnityEngine;
using TMPro;

public static class EditorState
{
    public static int[,] gridData;      // 15x10
    public static Vector2Int? startPoint;
    public static int startRange;
    public static int[] towerCounts;
    public static bool hasData = false;

    public static void Save(GridManagerEditor gridManager, int startRange, int[] towerCounts)
    {
        int[,] data = gridManager.GetStorageData();
        gridData = new int[15, 10];
        for (int i = 0; i < 15; i++)
            for (int j = 0; j < 10; j++)
                gridData[i, j] = data[i, j];
        startPoint = gridManager.GetStartPoint();
        EditorState.startRange = startRange;
        EditorState.towerCounts = (int[])towerCounts.Clone();
        hasData = true;
    }

    public static void Restore(GridManagerEditor gridManager, TowerInventory towerInventory, TMP_InputField startRangeInput)
    {
        if (!hasData) return;
        // 恢复网格
        for (int i = 0; i < 15; i++)
            for (int j = 0; j < 10; j++)
                gridManager.SetCellValue(j, i, gridData[i, j]); // 注意坐标转换：存储 (row,col) -> UI (col,row)
        // 恢复起点
        if (startPoint.HasValue)
            gridManager.SetStartPoint(startPoint.Value.y, startPoint.Value.x);
        // 恢复塔数量
        for (int r = 1; r <= 5; r++)
        {
            int idx = r - 1;
            if (towerInventory != null && towerInventory.countInputs != null && idx < towerInventory.countInputs.Length)
                towerInventory.countInputs[idx].text = towerCounts[idx].ToString();
        }
        // 恢复起点范围
        startRangeInput.text = startRange.ToString();
        hasData = false; // 恢复后清除，避免下次误用
    }
}