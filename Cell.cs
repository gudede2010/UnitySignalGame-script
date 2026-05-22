using UnityEngine;

public class Cell : MonoBehaviour
{
    [Header("位置信息")]
    public Vector2Int gridPos;

    [Header("当前类型（与Pygame编码一致）")]
    public int cellType;   // 0空地，-1普通障碍，-2信号阻断障碍，2塔，3起始塔，4终点，5黑客，6点亮终点

    private SpriteRenderer spriteRenderer;
    private Color baseColor;          // 无信号时的原始颜色（仅空地/墙有意义）

    [Header("精灵资源（请在Inspector中拖拽赋值）")]
    public Sprite emptySprite;
    public Sprite startSprite;
    public Sprite endSprite;
    public Sprite endLightedSprite;
    public Sprite endEncryptedSprite;       // 加密信号覆盖的终点
    public Sprite hackerSprite;
    public Sprite hackerLightedSprite;      // 普通信号覆盖的黑客（触发失败）
    public Sprite hackerEncryptedSprite;    // 加密信号覆盖的黑客（穿透）
    public Sprite towerSprite;
    public Sprite magnifierSprite;    
    public Sprite reducerSprite;
    

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
    }

    public void SetType(int type)
    {
        cellType = type;
        UpdateAppearance();
    }

    private void UpdateAppearance()
{
    spriteRenderer.color = Color.white;

    switch (cellType)
    {
        case 0:  // 空地
            if(emptySprite != null) spriteRenderer.sprite = emptySprite;
            spriteRenderer.color = Color.gray;
            baseColor = spriteRenderer.color;
            break;
        case -1:
            spriteRenderer.color = new Color(0.1f, 0.1f, 0.6f);
            baseColor = spriteRenderer.color;
            break;
        case -2:
            spriteRenderer.color = new Color(0.5f, 0.1f, 0.1f);
            baseColor = spriteRenderer.color;
            break;
        case 2:
            if (towerSprite != null) spriteRenderer.sprite = towerSprite;
            else spriteRenderer.color = Color.green;
            break;
        case 3:
            if (startSprite != null) spriteRenderer.sprite = startSprite;
            else spriteRenderer.color = Color.green;
            break;
        case 4:
            if (endSprite != null) spriteRenderer.sprite = endSprite;
            else spriteRenderer.color = Color.magenta;
            break;
        case 5:
            if (hackerSprite != null) spriteRenderer.sprite = hackerSprite;
            else spriteRenderer.color = Color.red;
            break;
        case 6:  // 放大格
            if (magnifierSprite != null) spriteRenderer.sprite = magnifierSprite;
            else spriteRenderer.color = new Color(0.6f, 0.9f, 0.6f); // 浅绿
            baseColor = spriteRenderer.color;
            break;
        case 7:  // 缩小格
            if (reducerSprite != null) spriteRenderer.sprite = reducerSprite;
            else spriteRenderer.color = new Color(0.9f, 0.7f, 0.4f); // 浅橙
            baseColor = spriteRenderer.color;
            break;
        case 8:  // 加密格
            if(emptySprite != null) spriteRenderer.sprite = emptySprite;
            spriteRenderer.color = new Color(0.5f, 0.8f, 1f);
            baseColor = spriteRenderer.color;
            break;
        case 9:  // 解密格
            if(emptySprite != null) spriteRenderer.sprite = emptySprite;
            spriteRenderer.color = new Color(1f, 0.6f, 0.6f);
            baseColor = spriteRenderer.color;
            break;
        default:
            spriteRenderer.sprite = null;
            spriteRenderer.color = Color.white;
            break;
    }
}

    /// <summary>
    /// 设置信号高亮（仅对空地及普通障碍有效）
    /// </summary>
    /// <param name="signalStrength">信号强度，0 = 无信号，>0 表示强度（1~5）</param>
    public void SetSignalHighlight(int signalStrength, bool encrypted = false)
    {
        // 阻断墙永远不显示信号
        if (cellType == -2) return;

        if (cellType == 6 || cellType == 7 || cellType == 8 || cellType == 9)
        {
            if (signalStrength > 0)
            {
                float t = Mathf.Clamp01((signalStrength - 1) / 4f);
                Color terrainColor = GetTerrainBaseColor();
                Color signalColor = encrypted ? new Color(0.2f, 1f, 0.2f) : new Color(1f, 1f, 0.5f);
                spriteRenderer.color = Color.Lerp(terrainColor, signalColor, 0.5f + t * 0.3f);
            }
            else
            {
                spriteRenderer.color = GetTerrainBaseColor();
            }
            return;
        }

        if (cellType == 0) // 空地：黄色渐变（普通）或绿色渐变（加密）
        {
            if (signalStrength > 0)
            {
                float t = Mathf.Clamp01((signalStrength - 1) / 4f);
                if (encrypted)
                {
                    // 加密信号：淡绿 → 亮绿
                    Color weak = new Color(0.5f, 0.8f, 0.5f);
                    Color strong = new Color(0.2f, 1f, 0.2f);
                    spriteRenderer.color = Color.Lerp(weak, strong, t);
                }
                else
                {
                    // 普通信号：保留你原有的黄色渐变
                    Color noSignal = new Color(0.5f, 0.5f, 0.5f);
                    Color fullSignal = new Color(1f, 1f, 0.5f);
                    spriteRenderer.color = Color.Lerp(noSignal, fullSignal, 0.6f + t * 0.2f);
                }
            }
            else
            {
                spriteRenderer.color = new Color(0.5f, 0.5f, 0.5f);
            }
        }
        else if (cellType == -1) // 普通墙：亮度提升（加密信号时偏青绿，普通信号保持原蓝）
        {
            if (signalStrength > 0)
            {
                float t = Mathf.Clamp01(signalStrength / 5f);
                Color baseWall = new Color(0.1f, 0.1f, 0.6f);
                Color target;
                if (encrypted)
                    target = new Color(0.3f, 0.6f, 0.5f); // 偏青绿
                else
                    target = new Color(0.3f, 0.3f, 0.8f); // 亮蓝
                spriteRenderer.color = Color.Lerp(baseWall, target, 0.2f + t * 0.2f);
            }
            else
            {
                spriteRenderer.color = baseColor;
            }
        }
        else if (cellType == 4) // 终点
        {
            if (signalStrength > 0)
            {
                if (encrypted && endEncryptedSprite != null)
                    spriteRenderer.sprite = endEncryptedSprite;
                else if (endLightedSprite != null) // 普通信号且有点亮图片
                    spriteRenderer.sprite = endLightedSprite;
                else
                    spriteRenderer.sprite = endSprite;
                spriteRenderer.color = Color.white;
            }
            else
            {
                spriteRenderer.sprite = endSprite;
                spriteRenderer.color = Color.white;
            }
        }
        else if (cellType == 5) // 黑客
        {
            if (signalStrength > 0)
            {
                if (encrypted && hackerEncryptedSprite != null)
                    spriteRenderer.sprite = hackerEncryptedSprite;
                else if (!encrypted && hackerLightedSprite != null)
                    spriteRenderer.sprite = hackerLightedSprite;
                else
                    spriteRenderer.sprite = hackerSprite;
                spriteRenderer.color = Color.white;
            }
            else
            {
                spriteRenderer.sprite = hackerSprite;
                spriteRenderer.color = Color.white;
            }
        }
        
    }
    private Color GetTerrainBaseColor()
    {
        switch (cellType)
        {
            case 6: return magnifierSprite != null ? Color.white : new Color(0.6f, 0.9f, 0.6f);
            case 7: return reducerSprite != null ? Color.white : new Color(0.9f, 0.7f, 0.4f);
            case 8: return new Color(0.5f, 0.8f, 1f);
            case 9: return new Color(1f, 0.6f, 0.6f);
            default: return Color.white;
        }
    }
}