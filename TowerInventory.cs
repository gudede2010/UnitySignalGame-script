using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class TowerInventory : MonoBehaviour
{
    public GameObject rowPrefab;            // 行预制体
    public Transform contentParent;         // 指向 ScrollView 的 Content 物体

    public TMP_InputField[] countInputs = new TMP_InputField[5];
    private int[] towerCounts = new int[5];   // 索引0对应范围1, 索引4对应范围5

    void Awake()
    {
        CreateRows();
    }

    void CreateRows()
    {
        for (int range = 1; range <= 5; range++)
        {
            int idx = range - 1;
            GameObject row = Instantiate(rowPrefab, contentParent);
            // 设置 RangeText 的文本
            TMP_Text rangeText = row.transform.Find("RangeText").GetComponent<TMP_Text>();
            rangeText.text = $"Range {range}";
            // 获取输入框
            TMP_InputField input = row.GetComponentInChildren<TMP_InputField>();
            if (input != null)
            {
                input.text = "0";
                int capturedIdx = idx;
                input.onValueChanged.AddListener((value) => OnCountChanged(capturedIdx, value));
                countInputs[idx] = input;
            }
        }
    }

    void OnCountChanged(int idx, string value)
    {
        if (int.TryParse(value, out int count))
        {
            if (count < 0) count = 0;
            towerCounts[idx] = count;
        }
        else
        {
            towerCounts[idx] = 0;
            if (countInputs[idx] != null) countInputs[idx].text = "0";
        }
    }
    
    public void SetTowerCounts(int[] counts)
    {
        for (int i = 0; i < 5 && i < counts.Length; i++)
        {
            towerCounts[i] = counts[i];
            if (countInputs[i] != null)
                countInputs[i].text = counts[i].ToString();
        }
    }

    public int[] GetTowerCounts()
    {
        return towerCounts;
    }
}