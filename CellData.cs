// CellData.cs
public enum TerrainType
{
    Empty,              // 0
    WallNormal,         // -1
    WallBlockSignal,    // -2
    EncryptZone,        // 8
    DecryptZone,        // 9
    AmplifyZone,        // 6 信号放大格
    ReduceZone          // 7 信号缩小格
}

public enum EntityType
{
    None,
    StartTower,         // 3
    PlayerTower,        // 2
    Hacker,             // 5
    EndPoint,           // 4
    EndPointLit         // 6 (运行时)
}

public class CellData
{
    public TerrainType terrain;
    public EntityType entity;
    public int towerRange;          // 塔的范围（仅当 entity 是塔时有效）
    // 信号值存储在 signalMap 中，不在此处

    public CellData()
    {
        terrain = TerrainType.Empty;
        entity = EntityType.None;
        towerRange = 0;
    }
}