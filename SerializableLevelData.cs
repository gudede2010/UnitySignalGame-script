[System.Serializable]
public class SerializableLevelData
{
    public int[] mapFlat;          // 展平的150个整数
    public int startRow, startCol, startRange;
    public int[] towerCounts = new int[5];
}