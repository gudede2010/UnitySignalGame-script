using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int rows = 15;
    public int columns = 10;
    public float cellSize = 50f; // 与Tilemap的Cell Size一致

    private Vector3 origin; // 网格原点（左下角位置）

    void Start()
    {
        // 计算原点：将Grid对象的位置作为原点，但为了居中，可以偏移
        // 这里我们简单地将原点设为Grid对象的位置
        origin = transform.position;
    }

    // 将屏幕坐标转换为网格坐标
    public Vector2Int ScreenToGrid(Vector2 screenPosition)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPosition);
        worldPos.z = 0; // 忽略Z轴

        // 计算相对于原点的偏移
        float offsetX = worldPos.x - origin.x;
        float offsetY = worldPos.y - origin.y;

        int gridX = Mathf.FloorToInt(offsetX / cellSize);
        int gridY = Mathf.FloorToInt(offsetY / cellSize);

        // 确保在网格范围内
        if (gridX < 0 || gridX >= rows || gridY < 0 || gridY >= columns)
            return new Vector2Int(-1, -1); // 无效

        return new Vector2Int(gridX, gridY);
    }

    // 将网格坐标转换为世界坐标（格子左下角）
    public Vector3 GridToWorld(int x, int y)
    {
        return new Vector3(origin.x + x * cellSize, origin.y + y * cellSize, 0);
    }

    // 绘制网格线（仅在Scene视图中可见，运行时不可见）
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.gray;
        for (int i = 0; i <= rows; i++)
        {
            Vector3 start = origin + new Vector3(i * cellSize, 0, 0);
            Vector3 end = origin + new Vector3(i * cellSize, columns * cellSize, 0);
            Gizmos.DrawLine(start, end);
        }
        for (int j = 0; j <= columns; j++)
        {
            Vector3 start = origin + new Vector3(0, j * cellSize, 0);
            Vector3 end = origin + new Vector3(rows * cellSize, j * cellSize, 0);
            Gizmos.DrawLine(start, end);
        }
    }
    public GameObject cellPrefab; // 在Inspector中指定Cell预制体
    private Dictionary<Vector2Int, Cell> cells = new Dictionary<Vector2Int, Cell>();

    // 生成所有Cell，根据当前关卡数据
    public void GenerateGrid(int[][] levelMap)
    {
        // 清除旧的Cell
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        cells.Clear();

        // 遍历所有格子
        for (int x = 0; x < rows; x++)
        {
            for (int y = 0; y < columns; y++)
            {
                Vector3 worldPos = GridToWorld(x, y) + new Vector3(cellSize/2, cellSize/2, 0); // 中心对齐
                GameObject cellObj = Instantiate(cellPrefab, worldPos, Quaternion.identity, transform);
                cellObj.name = $"Cell({x},{y})";

                Cell cell = cellObj.GetComponent<Cell>();
                cell.gridPos = new Vector2Int(x, y);
                // 设置初始类型
                cell.SetType(levelMap[x][y]);

                cells[new Vector2Int(x, y)] = cell;
            }
        }
    }

    // 获取指定坐标的Cell
    public Cell GetCell(Vector2Int pos)
    {
        if (cells.ContainsKey(pos))
            return cells[pos];
        return null;
    }
}

