using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class LevelPayload
{
    public int[][] map = new int[15][];
    public int startRow, startCol, startRange;
    public int[] towerCounts = new int[5];

    public LevelPayload()
    {
        for (int i = 0; i < 15; i++)
            map[i] = new int[10];
    }
}

public static class CurrentLevelData
{
    public const int Rows = 15;
    public const int Cols = 10;

    public static bool IsLoaded { get; private set; }
    public static bool IsCustomLevel { get; private set; }
    public static int BuiltinLevelIndex { get; private set; } = -1;

    public static LevelPayload InitialPayload { get; private set; }

    public static CellData[,] Cells { get; private set; }
    public static Dictionary<int, int> AvailableTowers { get; private set; }
    public static (int row, int col, int baseRange) StartTower { get; private set; }
    public static int[][] BaseMap { get; private set; }
    public static int EndCount { get; private set; }

    public static string PendingLevelCode { get; set; }

    private static LevelPayload pendingGamePayload;

    public static void SetForGameLoad(LevelPayload payload)
    {
        pendingGamePayload = DeepCopy(payload);
    }

    public static bool TryConsumePendingGameLoad()
    {
        if (pendingGamePayload == null) return false;
        InitialPayload = DeepCopy(pendingGamePayload);
        pendingGamePayload = null;
        LoadFromPayload(InitialPayload, isCustom: true, builtinIndex: -1);
        return true;
    }

    public static bool LoadFromCode(string code, bool isCustom, int builtinIndex = -1)
    {
        LevelPayload payload = Decode(code);
        if (payload == null) return false;
        InitialPayload = DeepCopy(payload);
        LoadFromPayload(InitialPayload, isCustom, builtinIndex);
        return true;
    }

    public static bool LoadBuiltin(int index)
    {
        if (index < 0 || index >= LevelData.LevelCodes.Length) return false;
        return LoadFromCode(LevelData.LevelCodes[index], isCustom: false, builtinIndex: index);
    }

    public static void ResetToInitial()
    {
        if (InitialPayload == null) return;
        InitializeFromPayload(DeepCopy(InitialPayload));
    }

    public static string Encode(LevelPayload data)
    {
        if (data == null) return "";
        int[] flatMap = new int[Rows * Cols];
        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Cols; j++)
                flatMap[i * Cols + j] = data.map[i][j];
        SerializableLevelData serializable = new SerializableLevelData
        {
            mapFlat = flatMap,
            startRow = data.startRow,
            startCol = data.startCol,
            startRange = data.startRange,
            towerCounts = data.towerCounts
        };
        string json = JsonUtility.ToJson(serializable);
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(json);
        return System.Convert.ToBase64String(bytes);
    }

    public static LevelPayload Decode(string code)
    {
        try
        {
            byte[] bytes = System.Convert.FromBase64String(code);
            string json = System.Text.Encoding.UTF8.GetString(bytes);
            var serializable = JsonUtility.FromJson<SerializableLevelData>(json);
            if (serializable == null) return null;

            LevelPayload data = new LevelPayload();
            for (int row = 0; row < Rows; row++)
                for (int col = 0; col < Cols; col++)
                    data.map[row][col] = serializable.mapFlat[row * Cols + col];
            data.startRow = serializable.startRow;
            data.startCol = serializable.startCol;
            data.startRange = serializable.startRange;
            data.towerCounts = serializable.towerCounts;
            return data;
        }
        catch
        {
            return null;
        }
    }

    public static LevelPayload DeepCopy(LevelPayload source)
    {
        if (source == null) return null;
        var copy = new LevelPayload();
        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Cols; j++)
                copy.map[i][j] = source.map[i][j];
        copy.startRow = source.startRow;
        copy.startCol = source.startCol;
        copy.startRange = source.startRange;
        for (int i = 0; i < 5; i++)
            copy.towerCounts[i] = source.towerCounts[i];
        return copy;
    }

    public static void InitializeFromPayload(LevelPayload payload)
    {
        int rows = Rows;
        int cols = Cols;

        BaseMap = new int[rows][];
        for (int i = 0; i < rows; i++)
        {
            BaseMap[i] = new int[cols];
            for (int j = 0; j < cols; j++)
                BaseMap[i][j] = payload.map[i][j];
        }

        StartTower = (payload.startRow, payload.startCol, payload.startRange);
        Cells = ConvertBaseMapToCellData(BaseMap, StartTower);

        AvailableTowers = new Dictionary<int, int>();
        for (int i = 0; i < payload.towerCounts.Length; i++)
        {
            int range = i + 1;
            int count = payload.towerCounts[i];
            if (count > 0) AvailableTowers[range] = count;
        }

        EndCount = 0;
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                if (BaseMap[i][j] == 4) EndCount++;
    }

    private static void LoadFromPayload(LevelPayload payload, bool isCustom, int builtinIndex)
    {
        IsCustomLevel = isCustom;
        BuiltinLevelIndex = builtinIndex;
        InitializeFromPayload(payload);
        IsLoaded = true;
    }

    public static CellData[,] ConvertBaseMapToCellData(int[][] map, (int row, int col, int range) startTower)
    {
        int rows = map.Length;
        int cols = rows > 0 ? map[0].Length : 0;
        CellData[,] data = new CellData[rows, cols];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int val = map[i][j];
                CellData cd = new CellData();
                switch (val)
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
                data[i, j] = cd;
            }
        }
        var (sx, sy, sr) = startTower;
        if (sx >= 0 && sx < rows && sy >= 0 && sy < cols && data[sx, sy].entity == EntityType.StartTower)
            data[sx, sy].towerRange = sr;
        return data;
    }

    public static LevelPayload CaptureFromEditor(GridManagerEditor gridManager, int startRange, int[] towerCounts)
    {
        if (gridManager == null) return null;
        var startPos = gridManager.GetStartPoint();
        if (!startPos.HasValue) return null;

        var data = new LevelPayload();
        int[,] storage = gridManager.GetStorageData();
        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Cols; j++)
                data.map[i][j] = storage[i, j];
        data.startRow = startPos.Value.x;
        data.startCol = startPos.Value.y;
        data.startRange = startRange;
        for (int i = 0; i < 5; i++)
            data.towerCounts[i] = i < towerCounts.Length ? towerCounts[i] : 0;
        return data;
    }

    public static void ApplyToEditor(LevelPayload payload, GridManagerEditor gridManager,
        TowerInventory towerInventory, TMP_InputField startRangeInput)
    {
        if (payload == null || gridManager == null) return;

        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Cols; j++)
                gridManager.SetCellValue(j, i, payload.map[i][j]);

        gridManager.ClearStartPoint();
        gridManager.SetStartPoint(payload.startCol, payload.startRow);

        if (towerInventory != null)
            towerInventory.SetTowerCounts(payload.towerCounts);

        if (startRangeInput != null)
            startRangeInput.text = payload.startRange.ToString();
    }

    public static void Clear()
    {
        IsLoaded = false;
        IsCustomLevel = false;
        BuiltinLevelIndex = -1;
        InitialPayload = null;
        Cells = null;
        AvailableTowers = null;
        BaseMap = null;
        EndCount = 0;
        pendingGamePayload = null;
    }

    public static void ClearPending()
    {
        PendingLevelCode = null;
    }
}
