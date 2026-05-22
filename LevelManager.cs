using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    private const int NORMAL_SIGNAL_BASE = 10;
    private const int ENCRYPT_SIGNAL_BASE = 20;

    public enum LoseReason { Hacker, NoTower }
    public LoseReason loseReason;

    public GridManager gridManager;

    // 当前关卡索引（仅用于内置关卡显示提示消息）
    private int currentLevel = 0;

    // 游戏数据
    private int[][] baseMap;
    private int[][] signalMap;
    private CellData[,] cellData;
    private Dictionary<int, int> availableTowers;
    private int endCount;
    private (int, int, int) startTower;

    // 放置的塔
    private Dictionary<Vector2Int, int> placedTowersBaseRange = new Dictionary<Vector2Int, int>();
    private Dictionary<Vector2Int, int> placedTowersActualRange = new Dictionary<Vector2Int, int>();
    private Dictionary<Vector2Int, bool> towerOutputEncrypted = new Dictionary<Vector2Int, bool>();

    private int holdingRange = 0;
    private string gameStatus = "playing";
    public bool isCustomLevel = false;

    // 事件
    public System.Action onAvailableTowersChanged;
    public System.Action<string> onGameStatusChanged;
    public System.Action<int> onHoldingTowerChanged;

    private UIMessageManager uiMessageManager;
    private Stack<TowerPlacementRecord> placementHistory = new Stack<TowerPlacementRecord>();

    private class TowerPlacementRecord
    {
        public Vector2Int position;
        public int baseRangeUsed;
        public int actualRangeUsed;
        public bool wasEncryptedOutput;
    }

    void Awake()
    {
        uiMessageManager = FindObjectOfType<UIMessageManager>();

        if (CurrentLevelData.TryConsumePendingGameLoad())
        {
            isCustomLevel = true;
            if (ApplyLoadedLevelState())
                ShowMessage("Custom Level Loaded. Win to get share code!", 5f);
            return;
        }

        if (CurrentLevelData.IsLoaded)
        {
            isCustomLevel = CurrentLevelData.IsCustomLevel;
            currentLevel = CurrentLevelData.BuiltinLevelIndex >= 0
                ? CurrentLevelData.BuiltinLevelIndex
                : 0;
            if (ApplyLoadedLevelState())
            {
                if (!isCustomLevel && currentLevel < LevelData.LevelStartMessages.Length)
                    ShowMessage(LevelData.LevelStartMessages[currentLevel], 10f);
                else if (isCustomLevel)
                    ShowMessage("Custom Level Loaded. Win to get share code!", 5f);
            }
            return;
        }

        currentLevel = 0;
        if (CurrentLevelData.LoadBuiltin(0) && ApplyLoadedLevelState())
        {
            ShowMessage(LevelData.LevelStartMessages[currentLevel], 10f);
            isCustomLevel = false;
        }
    }

    private bool ApplyLoadedLevelState()
    {
        if (CurrentLevelData.BaseMap == null || CurrentLevelData.Cells == null)
            return false;

        baseMap = CurrentLevelData.BaseMap;
        cellData = CurrentLevelData.Cells;
        availableTowers = CurrentLevelData.AvailableTowers;
        startTower = CurrentLevelData.StartTower;
        endCount = CurrentLevelData.EndCount;

        int rows = baseMap.Length;
        int cols = baseMap[0].Length;

        signalMap = new int[rows][];
        for (int i = 0; i < rows; i++)
        {
            signalMap[i] = new int[cols];
            for (int j = 0; j < cols; j++)
                signalMap[i][j] = baseMap[i][j];
        }

        gridManager.GenerateGrid(baseMap);

        placedTowersBaseRange.Clear();
        placedTowersActualRange.Clear();
        towerOutputEncrypted.Clear();
        placementHistory.Clear();

        var (sx, sy, sr) = startTower;
        Vector2Int startPos = new Vector2Int(sx, sy);
        Cell startCell = gridManager.GetCell(startPos);
        if (startCell != null)
        {
            startCell.SetType(3);
            int actualRange = GetActualRangeForTower(startPos, sr);
            placedTowersBaseRange[startPos] = sr;
            placedTowersActualRange[startPos] = actualRange;

            TerrainType terrain = cellData[sx, sy].terrain;
            bool outputEncrypted = (terrain == TerrainType.EncryptZone);
            if (terrain == TerrainType.DecryptZone) outputEncrypted = false;
            towerOutputEncrypted[startPos] = outputEncrypted;

            cellData[sx, sy].entity = EntityType.StartTower;
            cellData[sx, sy].towerRange = actualRange;
        }

        holdingRange = 0;
        gameStatus = "playing";
        loseReason = LoseReason.Hacker;

        CalculateSignal();

        onAvailableTowersChanged?.Invoke();
        onGameStatusChanged?.Invoke(gameStatus);

        return true;
    }
    private string GetTerrainName(TerrainType t)
    {
        switch (t)
        {
            case TerrainType.AmplifyZone: return "Amplifier";
            case TerrainType.ReduceZone: return "Reducer";
            case TerrainType.EncryptZone: return "Encrypter";
            case TerrainType.DecryptZone: return "Decrypter";
            default: return "normal";
        }
    }

    // 计算塔的实际范围（受地形影响）
    private int GetActualRangeForTower(Vector2Int pos, int baseRange)
    {
        TerrainType terrain = cellData[pos.x, pos.y].terrain;
        int actual = baseRange;
        if (terrain == TerrainType.AmplifyZone) actual = baseRange + 1;
        else if (terrain == TerrainType.ReduceZone) actual = baseRange - 1;
        if (actual < 1) actual = 1;
        return actual;
    }

    // ------------------------------------------------------------
    // 塔放置相关
    // ------------------------------------------------------------
    public Dictionary<int, int> GetAvailableTowers() => availableTowers;

    public void SetHoldingTower(int range)
    {
        if (gameStatus != "playing") return;
        if (availableTowers.ContainsKey(range) && availableTowers[range] > 0)
        {
            holdingRange = range;
            onHoldingTowerChanged?.Invoke(range);
            ShowMessage($"Holding tower of range {range}");
        }
        else
            ShowMessage("Not enough towers for this range");
    }

    public void ClearHoldingTower()
    {
        holdingRange = 0;
        onHoldingTowerChanged?.Invoke(0);
    }

    public bool TryPlaceTower(Vector2Int pos)
    {
        if (gameStatus != "playing") return false;
        if (holdingRange == 0)
        {
            ShowMessage("Please select a tower first");
            return false;
        }

        Cell cell = gridManager.GetCell(pos);
        if (cell == null) return false;

        // 使用 cellData 检查地形和实体
        TerrainType terrain = cellData[pos.x, pos.y].terrain;
        EntityType entity = cellData[pos.x, pos.y].entity;

        if (terrain == TerrainType.WallNormal || terrain == TerrainType.WallBlockSignal ||
            entity == EntityType.Hacker || entity == EntityType.EndPoint)
        {
            ShowMessage("Cannot place tower here");
            return false;
        }

        if (placedTowersBaseRange.ContainsKey(pos))
        {
            ShowMessage("There is already a tower here");
            return false;
        }

        // 必须有信号（普通信号 11-15 或加密信号 21-25）
        int signalValue = GetSignalAt(pos);
        if (signalValue <= 0)
        {
            ShowMessage("No signal here, cannot place tower");
            return false;
        }

        if (!availableTowers.ContainsKey(holdingRange) || availableTowers[holdingRange] <= 0)
        {
            ShowMessage("Not enough towers of this range");
            return false;
        }

        // 计算实际范围
        int actualRange = GetActualRangeForTower(pos, holdingRange);

        // 确定输出信号类型
        bool inputEncrypted = (signalMap[pos.x][pos.y] >= ENCRYPT_SIGNAL_BASE + 1);
        bool outputEncrypted;
        if (terrain == TerrainType.EncryptZone)
            outputEncrypted = true;
        else if (terrain == TerrainType.DecryptZone)
            outputEncrypted = false;
        else
            outputEncrypted = inputEncrypted; // 跟随输入

        // 扣除塔数量
        availableTowers[holdingRange]--;
        if (availableTowers[holdingRange] == 0)
            availableTowers.Remove(holdingRange);

        // 放置塔
        cell.SetType(2);
        placedTowersBaseRange[pos] = holdingRange;
        placedTowersActualRange[pos] = actualRange;
        towerOutputEncrypted[pos] = outputEncrypted;
        // 更新 cellData
        cellData[pos.x, pos.y].entity = EntityType.PlayerTower;
        cellData[pos.x, pos.y].towerRange = actualRange;

        string terrainName = GetTerrainName(terrain);
        string message = "";
        if (terrain == TerrainType.AmplifyZone || terrain == TerrainType.ReduceZone)
        {
            message = $"Placed tower: base range {holdingRange}, {terrainName} -> actual range {actualRange}";
        }
        else if (terrain == TerrainType.EncryptZone || terrain == TerrainType.DecryptZone)
        {
            string outputType = outputEncrypted ? "encrypted" : "normal";
            message = $"Placed tower on {terrainName}: output {outputType} (range {actualRange})";
        }
        else
        {
            string outputType = outputEncrypted ? "encrypted" : "normal";
            message = $"Placed tower: range {actualRange}";
        }
        ShowMessage(message);

        placementHistory.Push(new TowerPlacementRecord
        {
            position = pos,
            baseRangeUsed = holdingRange,
            actualRangeUsed = actualRange,
            wasEncryptedOutput = outputEncrypted
        });

        holdingRange = 0;
        onAvailableTowersChanged?.Invoke();
        onHoldingTowerChanged?.Invoke(0);
        CalculateSignal();
        CheckTowerShortage();

        return true;
    }

    // ------------------------------------------------------------
    // 信号传播（支持加密/解密）
    // ------------------------------------------------------------
    private void CalculateSignal()
    {
        if (signalMap == null) return;
        int rows = signalMap.Length;
        int cols = rows > 0 ? signalMap[0].Length : 0;

        // 重置信号层
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                signalMap[i][j] = baseMap[i][j];

        // 标记已放置的塔（临时标记为2）
        foreach (var pos in placedTowersBaseRange.Keys)
        {
            signalMap[pos.x][pos.y] = 2;
        }

        // 从每个塔传播信号，使用存储的输出类型和实际范围
        foreach (var kvp in placedTowersActualRange)
        {
            Vector2Int pos = kvp.Key;
            int actualRange = kvp.Value;
            bool encrypted = towerOutputEncrypted.GetValueOrDefault(pos, false);
            // 可选日志
            // if (encrypted) Debug.Log($"加密塔 at ({pos.x},{pos.y}) actualRange={actualRange}");
            CalculateTowerArea(pos.x, pos.y, actualRange, encrypted);
        }

        // 更新视觉
        UpdateAllCellsAppearance();

        // 胜利/失败判定
        bool allEndsCovered = true;
        bool hackerCovered = false;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (cellData[i, j].entity == EntityType.EndPoint)
                {
                    int sig = signalMap[i][j];
                    if (sig < NORMAL_SIGNAL_BASE + 1 || sig > NORMAL_SIGNAL_BASE + 5)
                        allEndsCovered = false;
                }
                else if (cellData[i, j].entity == EntityType.Hacker)
                {
                    int sig = signalMap[i][j];
                    if (sig >= NORMAL_SIGNAL_BASE + 1 && sig <= NORMAL_SIGNAL_BASE + 5)
                        hackerCovered = true;
                }
            }
        }

        if (hackerCovered && gameStatus == "playing")
        {
            gameStatus = "lose";
            loseReason = LoseReason.Hacker;
            onGameStatusChanged?.Invoke("lose");
        }
        else if (allEndsCovered && gameStatus == "playing")
        {
            gameStatus = "win";
            onGameStatusChanged?.Invoke("win");
        }
    }

    private void CalculateTowerArea(int x, int y, int remainingRange, bool encrypted)
    {
        if (remainingRange <= 0) return;

        int[] dx = { 0, 1, 0, -1 };
        int[] dy = { 1, 0, -1, 0 };

        for (int i = 0; i < 4; i++)
        {
            int tx = x + dx[i];
            int ty = y + dy[i];
            if (tx < 0 || tx >= signalMap.Length || ty < 0 || ty >= signalMap[0].Length)
                continue;

            int currentCellVal = signalMap[tx][ty];
            TerrainType terrain = cellData[tx, ty].terrain;
            EntityType entity = cellData[tx, ty].entity;

            // 信号阻断墙直接跳过
            if (terrain == TerrainType.WallBlockSignal)
                continue;

            // 解密格：如果当前信号是加密，则转为普通
            bool willBeEncrypted = encrypted;

            int newSignalValue = (willBeEncrypted ? ENCRYPT_SIGNAL_BASE : NORMAL_SIGNAL_BASE) + remainingRange;

            // 判断是否可以覆盖原有信号
            bool canOverwrite = false;
            if (currentCellVal == -1 || currentCellVal == 0 || currentCellVal == 4 || currentCellVal == 5 || currentCellVal == 6 || currentCellVal == 7 || currentCellVal == 8 || currentCellVal == 9)
            {
                canOverwrite = true;
            }
            else if (currentCellVal >= NORMAL_SIGNAL_BASE + 1 && currentCellVal <= NORMAL_SIGNAL_BASE + 5) // 普通信号
            {
                if (!willBeEncrypted && newSignalValue > currentCellVal)
                    canOverwrite = true;
                // 加密信号不能覆盖普通信号
            }
            else if (currentCellVal >= ENCRYPT_SIGNAL_BASE + 1 && currentCellVal <= ENCRYPT_SIGNAL_BASE + 5) // 加密信号
            {
                if (willBeEncrypted && newSignalValue > currentCellVal)
                    canOverwrite = true;
                else if (!willBeEncrypted) // 普通信号覆盖加密信号
                    canOverwrite = true;
            }

            if (canOverwrite)
                signalMap[tx][ty] = newSignalValue;

            // 特殊效果：仅普通信号触发黑客失败（立即失败）
            if (!willBeEncrypted && entity == EntityType.Hacker && canOverwrite)
            {
                gameStatus = "lose";
                loseReason = LoseReason.Hacker;
                onGameStatusChanged?.Invoke("lose");
            }

            // 递归传播
            CalculateTowerArea(tx, ty, remainingRange - 1, willBeEncrypted);
        }
    }

    // ------------------------------------------------------------
    // 视觉更新（支持加密高亮）
    // ------------------------------------------------------------
    private void UpdateAllCellsAppearance()
    {
        for (int i = 0; i < signalMap.Length; i++)
        {
            for (int j = 0; j < signalMap[i].Length; j++)
            {
                Cell cell = gridManager.GetCell(new Vector2Int(i, j));
                if (cell == null) continue;

                int val = signalMap[i][j];
                if (val == 2 || val == 3) continue; // 塔由 SetType 管理

                int strength = 0;
                bool encrypted = false;
                if (val >= NORMAL_SIGNAL_BASE + 1 && val <= NORMAL_SIGNAL_BASE + 5)
                {
                    strength = val - NORMAL_SIGNAL_BASE;
                    encrypted = false;
                }
                else if (val >= ENCRYPT_SIGNAL_BASE + 1 && val <= ENCRYPT_SIGNAL_BASE + 5)
                {
                    strength = val - ENCRYPT_SIGNAL_BASE;
                    encrypted = true;
                }
                cell.SetSignalHighlight(strength, encrypted);
            }
        }
    }

    private int GetSignalAt(Vector2Int pos)
    {
        int val = signalMap[pos.x][pos.y];
        if (val >= NORMAL_SIGNAL_BASE + 1 && val <= NORMAL_SIGNAL_BASE + 5)
            return val - NORMAL_SIGNAL_BASE;
        if (val >= ENCRYPT_SIGNAL_BASE + 1 && val <= ENCRYPT_SIGNAL_BASE + 5)
            return val - ENCRYPT_SIGNAL_BASE;
        return 0;
    }

    // ------------------------------------------------------------
    // 游戏状态控制
    // ------------------------------------------------------------
    public string GameStatus => gameStatus;
    public int GetHoldingRange() => holdingRange;
    public bool HasUndoHistory() => placementHistory.Count > 0;
    public void RestartLevel()
    {
        if (isCustomLevel && CurrentLevelData.InitialPayload != null)
        {
            CurrentLevelData.ResetToInitial();
            ApplyLoadedLevelState();
            ShowMessage("Custom Level Restarted");
        }
        else
        {
            if (CurrentLevelData.LoadBuiltin(currentLevel) && ApplyLoadedLevelState())
            {
                if (currentLevel < LevelData.LevelStartMessages.Length)
                    ShowMessage(LevelData.LevelStartMessages[currentLevel], 10f);
            }
            else
            {
                Debug.LogError($"Failed to restart level {currentLevel}");
            }
        }
        CalculateSignal();
        onAvailableTowersChanged?.Invoke();
        onGameStatusChanged?.Invoke(gameStatus);
    }

    public void NextLevel()
    {
        if (isCustomLevel)
        {
            // 自定义关卡没有“下一关”概念，可以提示或忽略
            Debug.Log("Custom level has no next level.");
            return;
        }
        if (currentLevel + 1 < LevelData.TotalLevels)
        {
            currentLevel++;
            LevelLoader.selectedLevel++;
            if (CurrentLevelData.LoadBuiltin(currentLevel) && ApplyLoadedLevelState())
            {
                if (currentLevel < LevelData.LevelStartMessages.Length)
                    ShowMessage(LevelData.LevelStartMessages[currentLevel], 10f);
            }
            else
            {
                Debug.LogError($"Failed to load next level {currentLevel}");
            }
        }
        else
        {
            Debug.Log("Congratulations! You've completed all levels.");
            // 可选：返回关卡选择界面或显示通关画面
        }
    }
    private void ShowMessage(string msg)
    {
        if (uiMessageManager != null)
            uiMessageManager.ShowMessage(msg);
    }
    private void ShowMessage(string msg, float t)
    {
        if (uiMessageManager != null)
            uiMessageManager.ShowMessage(msg,t);
    }
    public void UndoLastTower()
    {
        if (placementHistory.Count == 0) return;

        TowerPlacementRecord record = placementHistory.Pop();
        Vector2Int pos = record.position;

        // 移除塔
        placedTowersBaseRange.Remove(pos);
        placedTowersActualRange.Remove(pos);
        towerOutputEncrypted.Remove(pos);

        // 恢复塔数量（使用基础范围）
        int baseRange = record.baseRangeUsed;
        if (!availableTowers.ContainsKey(baseRange))
            availableTowers[baseRange] = 0;
        availableTowers[baseRange]++;

        // 恢复格子外观和 cellData
        Cell cell = gridManager.GetCell(pos);
        if (cell != null)
        {
            int originalType = baseMap[pos.x][pos.y];
            cell.SetType(originalType);
            // 重新解析 cellData
            CellData cd = new CellData();
            switch (originalType)
            {
                case 0: cd.terrain = TerrainType.Empty; cd.entity = EntityType.None; break;
                case -1: cd.terrain = TerrainType.WallNormal; cd.entity = EntityType.None; break;
                case -2: cd.terrain = TerrainType.WallBlockSignal; cd.entity = EntityType.None; break;
                case 2: cd.terrain = TerrainType.Empty; cd.entity = EntityType.PlayerTower; break;
                case 3: cd.terrain = TerrainType.Empty; cd.entity = EntityType.StartTower; break;
                case 4: cd.terrain = TerrainType.Empty; cd.entity = EntityType.EndPoint; break;
                case 5: cd.terrain = TerrainType.Empty; cd.entity = EntityType.Hacker; break;
                case 6: cd.terrain = TerrainType.AmplifyZone; cd.entity = EntityType.None; break;
                case 7: cd.terrain = TerrainType.ReduceZone; cd.entity = EntityType.None; break;
                case 8: cd.terrain = TerrainType.EncryptZone; cd.entity = EntityType.None; break;
                case 9: cd.terrain = TerrainType.DecryptZone; cd.entity = EntityType.None; break;
                default: cd.terrain = TerrainType.Empty; cd.entity = EntityType.None; break;
            }
            cellData[pos.x, pos.y] = cd;
        }

        CalculateSignal();
        onAvailableTowersChanged?.Invoke();
        ShowMessage($"Undo: removed tower (base range {baseRange})");
    }
    public void PauseGame()
    {
        if (gameStatus == "playing")
        {
            gameStatus = "paused";
            onGameStatusChanged?.Invoke("paused");
        }
    }

    public void ResumeGame()
    {
        if (gameStatus == "paused")
        {
            gameStatus = "playing";
            onGameStatusChanged?.Invoke("playing");
        }
    }
    private void CheckTowerShortage()
    {
        if (gameStatus != "playing") return;

        int remainingTowers = 0;
        foreach (int count in availableTowers.Values) remainingTowers += count;

        if (remainingTowers == 0)
        {
            // 检查是否有终点未被普通信号覆盖
            bool allEndsCovered = true;
            for (int i = 0; i < signalMap.Length; i++)
            {
                for (int j = 0; j < signalMap[i].Length; j++)
                {
                    if (cellData[i, j].entity == EntityType.EndPoint)
                    {
                        int sig = signalMap[i][j];
                        if (sig < NORMAL_SIGNAL_BASE + 1 || sig > NORMAL_SIGNAL_BASE + 5)
                        {
                            allEndsCovered = false;
                            break;
                        }
                    }
                }
                if (!allEndsCovered) break;
            }

            if (!allEndsCovered)
            {
                gameStatus = "lose";
                loseReason = LoseReason.NoTower;
                onGameStatusChanged?.Invoke("lose");
                Debug.Log("You Lose! No enough towers left.");
            }
        }
    }
}

