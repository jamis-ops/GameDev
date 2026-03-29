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

    [Header("Finish UI")]
    public GameObject finishImageUI;
    public TextMeshProUGUI scoreText;
    public float fadeDuration = 1f;

    [Header("Final Level / Post Credits")]
    public GameObject postCreditsUI;
    public float delayBeforeNextScene = 2f;
    public float delayBeforePostCredits = 2f;

    [Header("Final Level Sound")]
    public AudioSource finalLevelAudioSource;
    public AudioClip finalLevelFinishSound;

    private bool hasTriggered = false;
    private CanvasGroup finishCanvasGroup;
    private CanvasGroup postCreditsCanvasGroup;

    private float capturedFinalScore = 0f;
    private bool finalSoundPlayed = false;

    void Start()
    {
        if (finishImageUI != null)
        {
            finishCanvasGroup = finishImageUI.GetComponent<CanvasGroup>();

            if (finishCanvasGroup == null)
                finishCanvasGroup = finishImageUI.AddComponent<CanvasGroup>();

            finishCanvasGroup.alpha = 0f;
            finishCanvasGroup.interactable = false;
            finishCanvasGroup.blocksRaycasts = false;
            finishImageUI.SetActive(false);
        }

        if (postCreditsUI != null)
        {
            postCreditsCanvasGroup = postCreditsUI.GetComponent<CanvasGroup>();

            if (postCreditsCanvasGroup == null)
                postCreditsCanvasGroup = postCreditsUI.AddComponent<CanvasGroup>();

            postCreditsCanvasGroup.alpha = 0f;
            postCreditsCanvasGroup.interactable = false;
            postCreditsCanvasGroup.blocksRaycasts = false;
            postCreditsUI.SetActive(false);
        }

        // Auto-create an AudioSource if none is assigned
        if (finalLevelAudioSource == null)
        {
            finalLevelAudioSource = GetComponent<AudioSource>();

            if (finalLevelAudioSource == null)
            {
                finalLevelAudioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // Safe default settings for the final level sound
        if (finalLevelAudioSource != null)
        {
            finalLevelAudioSource.playOnAwake = false;
            finalLevelAudioSource.loop = false;
            finalLevelAudioSource.ignoreListenerPause = true;
            finalLevelAudioSource.spatialBlend = 0f;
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
                hasTriggered = false; // allow retry after collecting bags
                return;
            }

            TrySaveLevelCompletionProgress();

            EnemyChase.gameFinished = true;
            DiscayaWalk.isFinished = true;

            if (ScoreManager.instance != null)
            {
                capturedFinalScore = ScoreManager.instance.timer;
                ScoreManager.instance.StopTimer();
            }

            // Stop background music for all finished levels
            if (GameAudioManager.instance != null)
            {
                GameAudioManager.instance.StopForLevelFinish();
            }

            // Play finish sound only on the final level
            PlayFinalLevelFinishSound();

            StartCoroutine(ShowFinishUI());
        }
    }

    private bool IsLevel3()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        return currentScene.Contains("Level3");
    }

    private void PlayFinalLevelFinishSound()
    {
        if (!IsLevel3()) return;
        if (finalSoundPlayed) return;
        if (finalLevelAudioSource == null) return;

        if (finalLevelFinishSound == null)
        {
            Debug.LogWarning("[ExitDoorController] finalLevelFinishSound is not assigned.");
            return;
        }

        finalSoundPlayed = true;
        finalLevelAudioSource.clip = finalLevelFinishSound;
        finalLevelAudioSource.Play();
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
        if (finishImageUI != null)
        {
            finishImageUI.SetActive(true);
            finishImageUI.transform.SetAsLastSibling();
            yield return null;
        }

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
            t += Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(t / fadeDuration);

            if (finishCanvasGroup != null)
            {
                finishCanvasGroup.alpha = alpha;
                finishCanvasGroup.interactable = true;
                finishCanvasGroup.blocksRaycasts = true;
            }

            if (scoreText != null)
            {
                Color c = scoreText.color;
                c.a = alpha;
                scoreText.color = c;
            }

            yield return null;
        }

        // Normal levels: load next scene
        if (!string.IsNullOrEmpty(nextLevelSceneName))
        {
            yield return new WaitForSecondsRealtime(delayBeforeNextScene);
            SceneManager.LoadScene(nextLevelSceneName);
        }
        else
        {
            // Final level: show post credits instead of loading a new level
            yield return new WaitForSecondsRealtime(delayBeforePostCredits);

            if (postCreditsUI != null)
            {
                ShowPostCredits();
            }
            else
            {
                Debug.LogWarning("[ExitDoorController] Final level reached but postCreditsUI is not assigned.");
            }
        }
    }

    private void ShowPostCredits()
    {
        if (postCreditsUI == null) return;

        postCreditsUI.SetActive(true);
        postCreditsUI.transform.SetAsLastSibling();

        if (postCreditsCanvasGroup == null)
            postCreditsCanvasGroup = postCreditsUI.GetComponent<CanvasGroup>();

        if (postCreditsCanvasGroup != null)
        {
            postCreditsCanvasGroup.alpha = 1f;
            postCreditsCanvasGroup.interactable = true;
            postCreditsCanvasGroup.blocksRaycasts = true;
        }

        Time.timeScale = 0f;
    }
}