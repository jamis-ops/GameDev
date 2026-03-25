using UnityEngine;

public class MapStateManager : MonoBehaviour
{
    [Header("Map States")]
    public GameObject mapState1;
    public GameObject mapState2;
    public GameObject mapState3;

    private const string HighestUnlockedLevelKey = "HighestUnlockedLevel";

    private void Awake()
    {
        // Make sure default progress exists
        if (!PlayerPrefs.HasKey(HighestUnlockedLevelKey))
        {
            PlayerPrefs.SetInt(HighestUnlockedLevelKey, 1);
            PlayerPrefs.Save();
        }
    }

    private void Start()
    {
        RefreshMap();
    }

    private void OnEnable()
    {
        RefreshMap();
    }

    public void RefreshMap()
    {
        int highestUnlockedLevel = PlayerPrefs.GetInt(HighestUnlockedLevelKey, 1);

        Debug.Log("MapScene HighestUnlockedLevel: " + highestUnlockedLevel);

        ShowCorrectMap(highestUnlockedLevel);
    }

    public void ShowCorrectMap(int highestUnlockedLevel)
    {
        if (mapState1 != null) mapState1.SetActive(false);
        if (mapState2 != null) mapState2.SetActive(false);
        if (mapState3 != null) mapState3.SetActive(false);

        if (highestUnlockedLevel <= 1)
        {
            if (mapState1 != null) mapState1.SetActive(true);
        }
        else if (highestUnlockedLevel == 2)
        {
            if (mapState2 != null) mapState2.SetActive(true);
        }
        else
        {
            // highestUnlockedLevel 3 or more
            if (mapState3 != null) mapState3.SetActive(true);
        }
    }
}