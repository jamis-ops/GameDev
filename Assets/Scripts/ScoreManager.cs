using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [HideInInspector] public float timer = 0f;

    private bool isRunning = false;
    private bool gameFinished = false;

    [Header("Live Timer Display")]
    public TextMeshProUGUI liveTimerText;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        StartTimer();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        liveTimerText = GameObject.Find("LiveTimerText")?.GetComponent<TextMeshProUGUI>();

        if (!gameFinished)
        {
            StartTimer();
        }
    }

    private void Update()
    {
        if (!isRunning || gameFinished) return;

        timer += Time.deltaTime;

        if (liveTimerText != null)
        {
            liveTimerText.text = "Time: " + GetFormattedTime();
        }
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        if (gameFinished) return;

        isRunning = false;
        gameFinished = true;

        Debug.Log("✅ FINAL TIME: " + GetFormattedTime());
    }

    public void ResetTimer()
    {
        timer = 0f;
        isRunning = true;
        gameFinished = false;

        if (liveTimerText != null)
        {
            liveTimerText.text = "Time: 00:00";
        }

        Debug.Log("🔄 TIMER RESET");
    }

    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    // ✅ 🔥 THIS FIXES YOUR ERROR
    public string GetFinalScoreFormatted()
    {
        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}