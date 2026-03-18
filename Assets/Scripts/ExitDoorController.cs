using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ExitDoorController : MonoBehaviour
{
    public string nextLevelSceneName;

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