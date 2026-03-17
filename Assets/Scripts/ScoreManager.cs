using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [HideInInspector] public float timer = 0f;
    private bool isRunning = true;

    [Header("Live Timer Display (Optional)")]
    public TextMeshProUGUI liveTimerText; // Assign if you want (optional)

    [Header("Auto-Find Live Timer (Recommended)")]
    [Tooltip("If liveTimerText is missing, ScoreManager will search the scene for a TMP object by tag.")]
    public bool autoFindLiveTimerText = true;

    [Tooltip("Tag of the TMP object used for the live timer in gameplay scenes.")]
    public string liveTimerTextTag = "LiveTimerText";

    private float _nextFindTime = 0f;
    private const float FindInterval = 0.5f;

    private void Awake()
    {
        // Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // UI objects often get recreated on scene load.
        // If our reference is missing, try to rebind automatically.
        if (autoFindLiveTimerText && liveTimerText == null)
        {
            TryFindAndBindLiveTimerText();
        }

        // Update immediately so UI reflects current value.
        UpdateLiveTimerText();
    }

    private void Update()
    {
        // Recover automatically if the UI reference is missing.
        if (autoFindLiveTimerText && liveTimerText == null && Time.unscaledTime >= _nextFindTime)
        {
            _nextFindTime = Time.unscaledTime + FindInterval;
            TryFindAndBindLiveTimerText();
        }

        if (isRunning)
        {
            timer += Time.deltaTime;
            UpdateLiveTimerText();
        }
    }

    private void UpdateLiveTimerText()
    {
        if (liveTimerText != null)
        {
            liveTimerText.text = "Time: " + GetFormattedTime();
        }
    }

    private void TryFindAndBindLiveTimerText()
    {
        if (string.IsNullOrEmpty(liveTimerTextTag)) return;

        GameObject go = GameObject.FindWithTag(liveTimerTextTag);
        if (go == null) return;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        if (tmp == null) return;

        liveTimerText = tmp;
        UpdateLiveTimerText();
    }

    // Stop timer when player finishes level
    public void StopTimer()
    {
        isRunning = false;
        UpdateLiveTimerText();
    }

    // Reset timer for new game or replay
    public void ResetTimer()
    {
        timer = 0f;
        isRunning = true;
        UpdateLiveTimerText();
    }

    // Return timer formatted as MM:SS
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}