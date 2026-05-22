using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelEditorController : MonoBehaviour
{
    [Header("组件引用")]
    public GridManagerEditor gridManager;
    public TerrainPalette terrainPalette;
    public TowerInventory towerInventory;
    public Button testPlayButton;
    public Button backButton;
    public Button saveCodeButton;
    public GameObject codePanel;
    public TMP_Text codeText;
    public Button copyButton;
    public TMP_InputField startRangeInput;
    public Button startTerrainButton;  // 地形面板中的起点按钮

    private int startRange = 2;
    private bool isPlacingStart = false;

    void Start()
    {
        bool restoredFromPending = false;
        if (!string.IsNullOrEmpty(CurrentLevelData.PendingLevelCode))
        {
            LevelPayload payload = CurrentLevelData.Decode(CurrentLevelData.PendingLevelCode);
            if (payload != null)
            {
                CurrentLevelData.ApplyToEditor(payload, gridManager, towerInventory, startRangeInput);
                startRange = payload.startRange;
                restoredFromPending = true;
                Debug.Log("Loaded level from pending code.");
            }
            CurrentLevelData.ClearPending();
        }

        if (!restoredFromPending)
            EditorState.Restore(gridManager, towerInventory, startRangeInput);

        // 初始化起点按钮状态
        UpdateStartButtonState();

        // 原有初始化代码
        if (startRangeInput != null)
        {
            startRangeInput.text = startRange.ToString();
            startRangeInput.onValueChanged.AddListener(OnStartRangeChanged);
        }

        terrainPalette.OnTerrainSelected += OnTerrainSelected;
        gridManager.OnCellClicked += OnCellClicked;
        testPlayButton.onClick.AddListener(TestPlay);
        backButton.onClick.AddListener(() => SceneManager.LoadScene("StartScene"));
        copyButton.onClick.AddListener(CopyCodeToClipboard);
        
        saveCodeButton.interactable = false;
        codePanel.SetActive(false);

        if (!string.IsNullOrEmpty(CodeTransfer.pendingCode))
        {
            codeText.text = CodeTransfer.pendingCode;
            codePanel.SetActive(true);
            saveCodeButton.interactable = true;
            CodeTransfer.pendingCode = null;
        }

        saveCodeButton.onClick.RemoveAllListeners();
        saveCodeButton.onClick.AddListener(() => {
            if (!string.IsNullOrEmpty(codeText.text))
            {
                GUIUtility.systemCopyBuffer = codeText.text;
                Debug.Log("Code copied to clipboard");
                UIMessageManager msg = FindObjectOfType<UIMessageManager>();
                if (msg != null) msg.ShowMessage("Code copied!", 1f);
            }
        });
        
        Button closeButton = codePanel.transform.Find("CloseButton")?.GetComponent<Button>();
        if (closeButton != null)
            closeButton.onClick.AddListener(() => codePanel.SetActive(false));
    }

    void UpdateStartButtonState()
    {
        if (startTerrainButton != null)
        {
            bool hasStart = gridManager.GetStartPoint().HasValue;
            startTerrainButton.interactable = !hasStart;  // 有起点时禁用按钮
            // 可选：修改按钮颜色提示
            var colors = startTerrainButton.colors;
            colors.disabledColor = Color.gray;
            startTerrainButton.colors = colors;
        }
    }

    void OnStartRangeChanged(string value)
    {
        if (int.TryParse(value, out int range) && range >= 1)
            startRange = range;
        else
            startRange = 2;
        startRangeInput.text = startRange.ToString();
    }

    void OnTerrainSelected(int terrain)
    {
        // 如果选择的是起点（999）
        if (terrain == 999)
        {
            if (gridManager.GetStartPoint().HasValue)
            {
                Debug.Log("Start point already exists! Clear it first by painting another terrain over it.");
                isPlacingStart = false;
                return;
            }
            isPlacingStart = true;
        }
        else
        {
            isPlacingStart = false;
        }
        Debug.Log($"Selected terrain: {terrain}");
    }

    void OnCellClicked(int uiRow, int uiCol, int currentValue)
    {
        if (isPlacingStart)
        {
            // 放置起点（前面已确保无起点）
            if (gridManager.GetStartPoint() != null)
                gridManager.ClearStartPoint();
            gridManager.SetStartPoint(uiRow, uiCol);
            isPlacingStart = false;
            UpdateStartButtonState();
        }
        else
        {
            int newTerrain = terrainPalette.GetCurrentTerrain();
            var startPos = gridManager.GetStartPoint();
            // 检查是否覆盖了起点
            if (startPos.HasValue)
            {
                int startStorageRow = startPos.Value.x;
                int startStorageCol = startPos.Value.y;
                int startUiRow = startStorageCol;
                int startUiCol = startStorageRow;
                if (startUiRow == uiRow && startUiCol == uiCol)
                {
                    gridManager.ClearStartPoint();
                    UpdateStartButtonState();
                }
            }
            gridManager.SetCellValue(uiRow, uiCol, newTerrain);
        }
    }

    void TestPlay()
    {
        if (gridManager.GetStartPoint() == null)
        {
            Debug.LogWarning("No start point set!");
            return;
        }

        EditorState.Save(gridManager, startRange, towerInventory.GetTowerCounts());

        LevelPayload payload = CurrentLevelData.CaptureFromEditor(
            gridManager, startRange, towerInventory.GetTowerCounts());
        if (payload == null)
        {
            Debug.LogError("Failed to capture level from editor.");
            return;
        }

        CurrentLevelData.SetForGameLoad(payload);
        SceneManager.LoadScene("GameScene");
    }

    void CopyCodeToClipboard()
    {
        GUIUtility.systemCopyBuffer = codeText.text;
        Debug.Log("Code copied to clipboard");
    }

    string EncodeCurrentLevel()
    {
        LevelPayload payload = CurrentLevelData.CaptureFromEditor(
            gridManager, startRange, towerInventory.GetTowerCounts());
        return payload != null ? CurrentLevelData.Encode(payload) : "";
    }

    bool LoadLevelFromCode(string code)
    {
        LevelPayload payload = CurrentLevelData.Decode(code);
        if (payload == null) return false;
        CurrentLevelData.ApplyToEditor(payload, gridManager, towerInventory, startRangeInput);
        startRange = payload.startRange;
        return true;
    }
}