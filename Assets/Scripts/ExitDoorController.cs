using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ExitDoorController : MonoBehaviour
{
    public string nextLevelSceneName;

    // Optional: if assigned, we will use it to save progress.
    // If not assigned, ExitDoorController will try to auto-find LevelCompleteManager(s).
    public LevelCompleteManager levelCompleteManager;

    public GameObject finishImageUI;
    public TextMeshProUGUI scoreText;

    public float fadeDuration = 1f;

    private bool hasTriggered = false;
    private CanvasGroup finishCanvasGroup;

    private float capturedFinalScore = 0f;

    void Start()
    {
        if (finishImageUI != null)
        {
            finishCanvasGroup = finishImageUI.GetComponent<CanvasGroup>();

            if (finishCanvasGroup == null)
                finishCanvasGroup = finishImageUI.AddComponent<CanvasGroup>();

            finishCanvasGroup.alpha = 0f;
            finishImageUI.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasTriggered) return;

        if (collision.CompareTag("Player"))
        {
            hasTriggered = true;

            // Check if we are in Level 3 and if all bags are collected
            if (IsLevel3() && BagManager.instance != null && !BagManager.instance.AllBagsCollected())
            {
                Debug.Log("Collect all bags first before exiting!");
                return;  // Exit if all bags are not collected in Level 3
            }

            TrySaveLevelCompletionProgress();

            EnemyChase.gameFinished = true;
            DiscayaWalk.isFinished = true;

            if (ScoreManager.instance != null)
            {
                capturedFinalScore = ScoreManager.instance.timer;
                ScoreManager.instance.StopTimer();
            }

            StartCoroutine(ShowFinishUI());
        }
    }

    private bool IsLevel3()
    {
        // Check if the current level is Level 3 based on scene name or another identifier
        string currentScene = SceneManager.GetActiveScene().name;
        return currentScene.Contains("Level3"); // Assumes your scene names are like "Level1", "Level2", "Level3"
    }

    private void TrySaveLevelCompletionProgress()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        int inferredLevel = InferLevelNumberFromSceneName(sceneName);

        // Read current values for debugging
        int highestUnlockedBefore = PlayerPrefs.GetInt(ProgressKeys.HighestUnlockedLevel, 1);
        int lastCompletedBefore = PlayerPrefs.GetInt(ProgressKeys.LastCompletedLevel, 0);

        // Choose which LevelCompleteManager to use (prefer one matching inferred level).
        LevelCompleteManager chosen = levelCompleteManager;
        LevelCompleteManager[] managers = FindObjectsOfType<LevelCompleteManager>();
        if (managers != null && managers.Length > 0)
        {
            if (inferredLevel > 0)
            {
                foreach (var m in managers)
                {
                    if (m != null && m.currentLevel == inferredLevel)
                    {
                        chosen = m;
                        break;
                    }
                }
            }

            if (chosen == null)
            {
                chosen = managers[0];
            }
        }

        if (chosen != null)
        {
            Debug.Log("[ExitDoorController] Player reached exit door. sceneName=" + sceneName +
                      ", inferredLevel=" + inferredLevel + ", using LevelCompleteManager.currentLevel=" + chosen.currentLevel +
                      ", highestUnlockedBefore=" + highestUnlockedBefore + ", lastCompletedBefore=" + lastCompletedBefore);

            chosen.SaveCompletionProgress();

            int highestUnlockedAfter = PlayerPrefs.GetInt(ProgressKeys.HighestUnlockedLevel, 1);
            int lastCompletedAfter = PlayerPrefs.GetInt(ProgressKeys.LastCompletedLevel, 0);
            Debug.Log("[ExitDoorController] After SaveCompletionProgress(): highestUnlockedAfter=" + highestUnlockedAfter +
                      ", lastCompletedAfter=" + lastCompletedAfter);
        }
        else
        {
            // Fallback: update prefs directly using inferred level.
            int completedLevel = inferredLevel > 0 ? inferredLevel : 1;

            Debug.LogError("[ExitDoorController] No LevelCompleteManager found. Saving progress via fallback. completedLevel=" + completedLevel);

            PlayerPrefs.SetInt(ProgressKeys.LastCompletedLevel, completedLevel);

            int nextLevelToUnlock = completedLevel + 1;
            if (nextLevelToUnlock > highestUnlockedBefore)
            {
                PlayerPrefs.SetInt(ProgressKeys.HighestUnlockedLevel, nextLevelToUnlock);
            }

            PlayerPrefs.Save();

            int highestUnlockedAfter = PlayerPrefs.GetInt(ProgressKeys.HighestUnlockedLevel, 1);
            int lastCompletedAfter = PlayerPrefs.GetInt(ProgressKeys.LastCompletedLevel, 0);
            Debug.Log("[ExitDoorController] After fallback prefs update(): highestUnlockedAfter=" + highestUnlockedAfter +
                      ", lastCompletedAfter=" + lastCompletedAfter);
        }
    }

    private int InferLevelNumberFromSceneName(string sceneName)
    {
        // Expected pattern: "Level1", "Level2", "Level3"
        if (string.IsNullOrEmpty(sceneName))
            return 1;

        int digits = 0;
        int value = 0;
        for (int i = 0; i < sceneName.Length; i++)
        {
            char c = sceneName[i];
            if (c >= '0' && c <= '9')
            {
                digits++;
                value = value * 10 + (c - '0');
            }
        }

        return digits > 0 ? value : 1;
    }

    IEnumerator ShowFinishUI()
    {
        finishImageUI.SetActive(true);
        yield return null;

        int minutes = Mathf.FloorToInt(capturedFinalScore / 60f);
        int seconds = Mathf.FloorToInt(capturedFinalScore % 60f);

        string finalFormatted = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (scoreText != null)
        {
            scoreText.text = "Score: " + finalFormatted;

            Color c = scoreText.color;
            c.a = 0f;
            scoreText.color = c;
        }

        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(t / fadeDuration);

            if (finishCanvasGroup != null)
                finishCanvasGroup.alpha = alpha;

            if (scoreText != null)
            {
                Color c = scoreText.color;
                c.a = alpha;
                scoreText.color = c;
            }

            yield return null;
        }

        if (!string.IsNullOrEmpty(nextLevelSceneName))
        {
            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene(nextLevelSceneName);
        }
    }
}