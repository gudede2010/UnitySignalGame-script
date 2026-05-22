using UnityEngine;
using TMPro;
using System.Collections;

public class UIMessageManager : MonoBehaviour
{
    public TextMeshProUGUI messageText;
    public float displayDuration = 2f;      // 每条消息显示时间
    public float fadeOutTime = 0.5f;        // 淡出时间

    private Coroutine currentCoroutine;

    void Awake()
    {
        if (messageText == null)
            messageText = GetComponentInChildren<TextMeshProUGUI>();
        messageText.text = "";
    }

    public void ShowMessage(string message, float duration = -1f)
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);
        messageText.text = message;
        messageText.alpha = 1f;
        float actualDuration = duration > 0 ? duration : displayDuration;
        currentCoroutine = StartCoroutine(FadeOut(actualDuration));
    }

    private IEnumerator FadeOut(float delay)
    {
        yield return new WaitForSeconds(delay);
        float elapsed = 0;
        Color color = messageText.color;
        while (elapsed < fadeOutTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeOutTime);
            messageText.alpha = alpha;
            yield return null;
        }
        messageText.text = "";
        messageText.alpha = 1f;
        currentCoroutine = null;
    }
}