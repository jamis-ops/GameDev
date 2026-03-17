using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class ExitDoorController : MonoBehaviour
{
    [Header("Next Level Settings")]
    public string nextLevelSceneName;

    [Header("Finish UI")]
    public GameObject finishImageUI;

    [Header("Fade Settings")]
    public float fadeDuration = 1f;

    private bool hasTriggered = false;
    private Image finishImage;

    void Start()
    {
        if (finishImageUI != null)
        {
            finishImageUI.SetActive(false);

            finishImage = finishImageUI.GetComponent<Image>();
            if (finishImage != null)
            {
                Color c = finishImage.color;
                c.a = 0f;
                finishImage.color = c;
            }
        }

        // Reset timer at start
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.ResetTimer();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!hasTriggered && collision.CompareTag("Player"))
        {
            hasTriggered = true;

            // 🔥 Stop gameplay
            EnemyChase.gameFinished = true;
            DiscayaWalk.isFinished = true;

            // Stop live timer
            if (ScoreManager.instance != null)
            {
                ScoreManager.instance.StopTimer();
                Debug.Log("Final Time: " + ScoreManager.instance.GetFormattedTime());
            }

            StartCoroutine(ShowFinish());
        }
    }

    IEnumerator ShowFinish()
    {
        if (finishImageUI != null)
        {
            finishImageUI.SetActive(true);

            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                if (finishImage != null)
                {
                    Color c = finishImage.color;
                    c.a = Mathf.Lerp(0, 1, timer / fadeDuration);
                    finishImage.color = c;
                }
                yield return null;
            }
        }

        if (GameAudioManager.instance != null)
        {
            GameAudioManager.instance.StopMusic();
        }

        Time.timeScale = 0f;

        if (!string.IsNullOrEmpty(nextLevelSceneName))
        {
            StartCoroutine(LoadNextLevelAfterDelay(2f));
        }
    }

    IEnumerator LoadNextLevelAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevelSceneName);
    }
}