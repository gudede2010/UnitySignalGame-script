using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject towerButtonPrefab;
    public Transform towerPanel;
    public LevelManager levelManager;
    public GameObject dragGhostPrefab;

    private List<Button> towerButtons = new List<Button>();
    private GameObject dragGhost;
    private RectTransform dragGhostRect;
    private Canvas parentCanvas;

    private bool isDragging = false;
    private int dragTowerRange = 0;

    void Start()
    {
        if (levelManager != null)
        {
            levelManager.onAvailableTowersChanged += RefreshUI;
            levelManager.onGameStatusChanged += OnGameStatusChanged;   // 修正：确保包含在 if 块内
        }
        RefreshUI();

        if (dragGhostPrefab != null)
        {
            parentCanvas = FindObjectOfType<Canvas>();
            if (parentCanvas != null)
            {
                dragGhost = Instantiate(dragGhostPrefab, parentCanvas.transform);
                dragGhostRect = dragGhost.GetComponent<RectTransform>();
                dragGhost.SetActive(false);
            }
        }
    }

    void Update()
    {
        if (dragGhost != null && dragGhost.activeSelf)
        {
            UpdateGhostPosition(Input.mousePosition);
        }
    }

    private void UpdateGhostPosition(Vector2 screenPos)
    {
        if (parentCanvas != null && dragGhostRect != null)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentCanvas.transform as RectTransform,
                screenPos,
                parentCanvas.worldCamera,
                out localPoint);
            dragGhostRect.anchoredPosition = localPoint;
        }
        else
        {
            dragGhost.transform.position = screenPos;
        }
    }

    public void StartGhost(int towerRange)
    {
        if (dragGhost == null) return;
        dragGhost.SetActive(true);
        UpdateGhostPosition(Input.mousePosition);
    }

    public void StopGhost()
    {
        if (dragGhost != null)
            dragGhost.SetActive(false);
        isDragging = false;
        dragTowerRange = 0;
    }

    public void OnTowerDragStart(int range)
    {
        if (levelManager.GetAvailableTowers().ContainsKey(range) && levelManager.GetAvailableTowers()[range] > 0)
        {
            isDragging = true;
            dragTowerRange = range;
            StartGhost(range);
        }
    }

    public void OnTowerDragEnd(Vector2 screenPos)
    {
        if (!isDragging) return;
        ClickTester clickTester = FindObjectOfType<ClickTester>();
        if (clickTester != null)
        {
            clickTester.TryPlaceAtScreenPos(screenPos, dragTowerRange);
        }
        StopGhost();
        isDragging = false;
    }

    private void OnGameStatusChanged(string status)
    {
        if (status == "paused")
        {
            StopGhost();   // 修正：使用正确的方法名
        }
        else if (status == "playing")
        {
            if (levelManager != null && levelManager.GetHoldingRange() > 0)
            {
                StartGhost(levelManager.GetHoldingRange());   // 修正：使用正确的方法名
            }
        }
    }

    public void RefreshUI()
    {
        if (towerPanel != null)
            foreach (Transform child in towerPanel) Destroy(child.gameObject);
        towerButtons.Clear();

        var towers = levelManager?.GetAvailableTowers();
        if (towers == null || towers.Count == 0) return;

        foreach (var kvp in towers)
        {
            int range = kvp.Key;
            int count = kvp.Value;

            GameObject btnObj = Instantiate(towerButtonPrefab, towerPanel);
            TowerButtonUI tui = btnObj.GetComponent<TowerButtonUI>();
            if (tui == null) tui = btnObj.AddComponent<TowerButtonUI>();

            TextMeshProUGUI[] texts = btnObj.GetComponentsInChildren<TextMeshProUGUI>();
            foreach (var t in texts)
            {
                if (t.name == "RangeText") t.text = $"{range}";
                if (t.name == "CountText") t.text = $"x{count}";
            }
            tui.SetRange(range);

            Button btn = btnObj.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => {
                levelManager?.SetHoldingTower(range);
                StartGhost(range);
            });
            towerButtons.Add(btn);
        }
    }

    void OnDestroy()
    {
        if (levelManager != null)
            levelManager.onAvailableTowersChanged -= RefreshUI;
    }
}