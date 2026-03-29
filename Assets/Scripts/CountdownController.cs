using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CountdownController : MonoBehaviour
{
    [Header("UI Elements")]
    public Image countdownImage;

    [Header("Countdown Settings")]
    public Sprite[] countdownSprites;
    public Sprite goSprite;
    public float countdownTime = 1.0f;
    public float goTime = 0.8f;

    private Coroutine countdownRoutine;
    private bool hasStarted = false;

    void Awake()
    {
        if (countdownImage != null)
        {
            countdownImage.enabled = false;
            countdownImage.color = new Color(1f, 1f, 1f, 0f);
        }
    }

    void Start()
    {
        // 🚨 Prevent double start
        if (hasStarted) return;
        hasStarted = true;

        Time.timeScale = 0f;

        // Stop any music during countdown
        if (GameAudioManager.instance != null)
        {
            GameAudioManager.instance.StopMusicImmediately();
        }

        // Ensure only ONE coroutine runs
        if (countdownRoutine != null)
        {
            StopCoroutine(countdownRoutine);
        }

        countdownRoutine = StartCoroutine(CountdownCoroutine());
    }

    IEnumerator CountdownCoroutine()
    {
        // Show 3,2,1
        for (int i = 0; i < countdownSprites.Length; i++)
        {
            yield return ShowSprite(countdownSprites[i], countdownTime);
        }

        // Show GO
        if (goSprite != null)
        {
            yield return ShowSprite(goSprite, goTime);
        }

        // Hide UI
        if (countdownImage != null)
        {
            countdownImage.enabled = false;
        }

        // Resume game
        Time.timeScale = 1f;

        // Start music AFTER countdown
        if (GameAudioManager.instance != null)
        {
            GameAudioManager.instance.UnlockMusic();
            GameAudioManager.instance.PlayMusic();
        }
    }

    IEnumerator ShowSprite(Sprite sprite, float duration)
    {
        if (sprite == null || countdownImage == null) yield break;

        countdownImage.sprite = sprite;
        countdownImage.enabled = true;

        countdownImage.SetNativeSize();

        // Reset alpha every time
        countdownImage.color = new Color(1f, 1f, 1f, 0f);

        float t = 0f;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0f, 1f, t / duration);
            countdownImage.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }

        countdownImage.color = Color.white;

        yield return new WaitForSecondsRealtime(0.1f);
    }

    // 🚨 EXTRA SAFETY (prevents duplicate after reload)
    private void OnEnable()
    {
        hasStarted = false;
    }
}