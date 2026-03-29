using UnityEngine;
using TMPro;

public class BagManager : MonoBehaviour
{
    public static BagManager instance;

    public int totalBags = 2;
    private int collectedBags = 0;

    [Header("UI")]
    public TextMeshProUGUI bagText;

    [Header("Sound Effect")]
    public AudioClip bagSound;
    private AudioSource audioSource;

    private void Awake()
    {
        instance = this;

        // 🔥 Get or add AudioSource automatically
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f; // 2D sound
    }

    private void Start()
    {
        UpdateUI();
    }

    public void CollectBag()
    {
        collectedBags++;
        UpdateUI();

        // 🔥 PLAY SOUND WHEN BAG IS COLLECTED
        if (bagSound != null)
        {
            audioSource.PlayOneShot(bagSound);
        }
        else
        {
            Debug.LogWarning("[BagManager] No bagSound assigned!");
        }

        if (collectedBags >= totalBags)
        {
            Debug.Log("All bags collected!");
        }
    }

    public bool AllBagsCollected()
    {
        return collectedBags >= totalBags;
    }

    void UpdateUI()
    {
        if (bagText != null)
        {
            bagText.text = "Bags: " + collectedBags + " / " + totalBags;
        }
    }
}