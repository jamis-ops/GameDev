using UnityEngine;

public class JeepAudioController : MonoBehaviour
{
    public float detectionRange = 2.0f; 
    private AudioSource jeepSource;
    private Transform cameraTransform;

    void Start()
    {
        jeepSource = GetComponent<AudioSource>();
        
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        // 1. Check if Game Over is active
        // I see "FinishImage" and "GameOver" in your Hierarchy. 
        // We will look for them to see if they are active.
        GameObject gameOverPanel = GameObject.Find("FinishImage");

        if (gameOverPanel != null && gameOverPanel.activeInHierarchy)
        {
            if (jeepSource.isPlaying) jeepSource.Stop();
            return; // Exit Update so the distance logic below doesn't run
        }

        if (cameraTransform == null) return;

        // 2. Distance Logic
        float distance = Vector2.Distance(transform.position, cameraTransform.position);

        if (distance <= detectionRange)
        {
            if (!jeepSource.isPlaying) jeepSource.Play();
        }
        else
        {
            if (jeepSource.isPlaying) jeepSource.Stop();
        }
    }
}