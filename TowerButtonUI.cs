using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class TowerButtonUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public TextMeshProUGUI rangeText;
    public TextMeshProUGUI countText;
    private int myRange;

    private UIManager uiManager;

    void Start()
    {
        uiManager = FindObjectOfType<UIManager>();
        if (rangeText != null && int.TryParse(rangeText.text.Replace("范围", "").Trim(), out int r))
            myRange = r;
    }

    public void SetRange(int range)
    {
        myRange = range;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        uiManager?.OnTowerDragStart(myRange);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 虚影跟随已在 UIManager.Update 中自动处理，无需额外代码
        // 但为了保持拖拽期间不报错，可以留空
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        uiManager?.OnTowerDragEnd(eventData.position);
    }
}