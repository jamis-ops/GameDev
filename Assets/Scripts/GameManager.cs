using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game Over UI")]
    public GameObject gameOverUI;

    [Header("Optional")]
    public GameObject player;

    private bool isGameOver = false;
    private CanvasGroup gameOverCanvasGroup;
    private RectTransform gameOverRect;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (gameOverUI == null)
        {
            Debug.LogError("[GameManager] gameOverUI is not assigned.");
            return;
        }

        gameOverCanvasGroup = gameOverUI.GetComponent<CanvasGroup>();
        gameOverRect = gameOverUI.GetComponent<RectTransform>();

        HideGameOverImmediate();
    }

    private void HideGameOverImmediate()
    {
        if (gameOverUI == null) return;

        if (gameOverCanvasGroup != null)
        {
            gameOverCanvasGroup.alpha = 0f;
            gameOverCanvasGroup.interactable = false;
            gameOverCanvasGroup.blocksRaycasts = false;
        }

        gameOverUI.SetActive(false);
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("[GameManager] GameOver triggered.");

        // STOP BACKGROUND MUSIC HERE
        if (GameAudioManager.instance != null)
        {
            GameAudioManager.instance.StopForGameOver();
        }

        if (gameOverUI == null)
        {
            Debug.LogError("[GameManager] gameOverUI is NULL.");
            return;
        }

        // Show object first
        gameOverUI.SetActive(true);

        // Bring to front
        gameOverUI.transform.SetAsLastSibling();

        // Force visible if CanvasGroup exists
        if (gameOverCanvasGroup == null)
        {
            gameOverCanvasGroup = gameOverUI.GetComponent<CanvasGroup>();
        }

        if (gameOverCanvasGroup != null)
        {
            gameOverCanvasGroup.alpha = 1f;
            gameOverCanvasGroup.interactable = true;
            gameOverCanvasGroup.blocksRaycasts = true;
        }

        // Force centered full-screen panel if RectTransform exists
        if (gameOverRect == null)
        {
            gameOverRect = gameOverUI.GetComponent<RectTransform>();
        }

        if (gameOverRect != null)
        {
            gameOverRect.anchoredPosition = Vector2.zero;
            gameOverRect.localScale = Vector3.one;
        }

        Canvas.ForceUpdateCanvases();

        Debug.Log("[GameManager] Showing GameOver UI: " + gameOverUI.name);

        // TEMP: do not disable player yet while debugging UI
        // if (player != null)
        // {
        //     player.SetActive(false);
        // }

        Time.timeScale = 0f;
    }
}