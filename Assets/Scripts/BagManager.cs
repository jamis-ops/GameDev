using UnityEngine;
using TMPro;

public class BagManager : MonoBehaviour
{
    public static BagManager instance;

    public int totalBags = 2;
    private int collectedBags = 0;

    [Header("UI")]
    public TextMeshProUGUI bagText;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void CollectBag()
    {
        collectedBags++;
        UpdateUI();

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