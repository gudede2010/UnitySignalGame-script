using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class StoryManager : MonoBehaviour
{
    [Header("剧情图片")]
    public Sprite[] storyImages;
    public float displayDuration = 3f;

    [Header("语音旁白")]
    public AudioClip[] voiceOverClips;   // 与图片顺序对应的音频片段

    [Header("UI引用")]
    public GameObject storyPanel;
    public Image storyImage;
    public Button skipButton;

    private AudioSource audioSource;
    private int currentIndex = 0;

    void Start()
    {
        storyPanel.SetActive(false);
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (skipButton != null)
            skipButton.onClick.AddListener(SkipStory);
    }

    public void StartStory()
    {
        if (storyImages == null || storyImages.Length == 0)
        {
            Debug.LogWarning("没有设置剧情图片，直接跳过剧情。");
            EndStory();
            return;
        }

        storyPanel.SetActive(true);
        currentIndex = 0;
        ShowImage(currentIndex);
        PlayVoiceOver(currentIndex);
        StartCoroutine(PlayStory());
    }

    IEnumerator PlayStory()
    {
        while (currentIndex < storyImages.Length)
        {
            // 等待当前语音播放完毕（如果语音长度大于图片显示时间，以语音为准）
            float waitTime = displayDuration;
            if (voiceOverClips != null && currentIndex < voiceOverClips.Length && voiceOverClips[currentIndex] != null)
                waitTime = voiceOverClips[currentIndex].length;
            yield return new WaitForSeconds(waitTime);
            
            currentIndex++;
            if (currentIndex < storyImages.Length)
            {
                ShowImage(currentIndex);
                PlayVoiceOver(currentIndex);
            }
        }
        EndStory();
    }

    void ShowImage(int index)
    {
        if (storyImage != null && storyImages.Length > index)
            storyImage.sprite = storyImages[index];
    }

    void PlayVoiceOver(int index)
    {
        if (voiceOverClips != null && index < voiceOverClips.Length && voiceOverClips[index] != null)
        {
            audioSource.Stop();
            audioSource.clip = voiceOverClips[index];
            audioSource.Play();
        }
    }

    void SkipStory()
    {
        StopAllCoroutines();
        audioSource.Stop();
        EndStory();
    }

    void EndStory()
    {
        storyPanel.SetActive(false);
        SceneManager.LoadScene("LevelSelectScene");
    }
}