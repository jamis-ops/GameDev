using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CountdownController : MonoBehaviour
{
    [Header("UI Elements")]
    public Image countdownImage; // Image to display numbers and GO

    [Header("Countdown Settings")]
    public Sprite[] countdownSprites; // Array of 3,2,1
    public Sprite goSprite;           // GO image
    public float countdownTime = 1.0f; // Seconds per number
    public float goTime = 0.8f;        // Seconds for GO

    void Awake()
    {
        // Ensure image is hidden at start to prevent white box
        if (countdownImage != null)
        {
            countdownImage.enabled = false;
        }
    }

    void Start()
    {
        // Pause game
        Time.timeScale = 0f;

        // Start countdown
        StartCoroutine(CountdownCoroutine());
    }

    IEnumerator CountdownCoroutine()
    {
        // Show numbers 3,2,1
        for (int i = 0; i < countdownSprites.Length; i++)
        {
            yield return StartCoroutine(ShowSprite(countdownSprites[i], countdownTime));
        }

        // Show GO
        if (goSprite != null)
        {
            yield return StartCoroutine(ShowSprite(goSprite, goTime));
        }

        // Hide countdown
        if (countdownImage != null)
        {
            countdownImage.enabled = false;
        }

        // Resume game
        Time.timeScale = 1f;

        // ▶ START BACKGROUND MUSIC AFTER COUNTDOWN
        if (GameAudioManager.instance != null)
        {
            GameAudioManager.instance.PlayMusic();
        }
    }

    IEnumerator ShowSprite(Sprite sprite, float duration)
    {
        if (sprite == null || countdownImage == null) yield break;

        countdownImage.sprite = sprite;
        countdownImage.enabled = true;

        // Optional: scale to fit nicely
        countdownImage.SetNativeSize();

        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime; // ignore Time.timeScale
            float alpha = Mathf.Lerp(0f, 1f, t / duration);
            countdownImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        // Ensure fully visible
        countdownImage.color = Color.white;

        // Short pause to make number readable
        yield return new WaitForSecondsRealtime(0.1f);
    }
}