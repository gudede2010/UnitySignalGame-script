using UnityEngine;
using UnityEngine.UI;
using System;

public class TerrainPalette : MonoBehaviour
{
    public event Action<int> OnTerrainSelected;
    private int currentTerrain = 0;
    private Button[] terrainButtons;

    void Start()
    {
        // 手动绑定10个按钮（通过代码或 Inspector）
        // 假设按钮按顺序挂在 TerrainContainer 下
        Transform container = transform.Find("TerrainContainer");
        terrainButtons = new Button[container.childCount];
        for (int i = 0; i < container.childCount; i++)
        {
            terrainButtons[i] = container.GetChild(i).GetComponent<Button>();
            int index = i;
            terrainButtons[i].onClick.AddListener(() => SelectTerrain(index));
        }
        // 高亮第一个按钮
        SelectTerrain(0);
    }

    void SelectTerrain(int index)
    {
        // 根据索引映射到实际的地形值
        int[] terrainValues = { 0, -1, -2, 4, 5, 6, 7, 8, 9, 999 }; // 999 代表起点
        currentTerrain = terrainValues[index];
        OnTerrainSelected?.Invoke(currentTerrain);
        // 高亮当前选中的按钮（调整大小或颜色）
        foreach (var btn in terrainButtons)
        {
            btn.transform.localScale = Vector3.one;
        }
        terrainButtons[index].transform.localScale = Vector3.one * 1.07f;
    }

    public int GetCurrentTerrain() => currentTerrain;
}