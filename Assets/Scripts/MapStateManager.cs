using UnityEngine;

public class MapStateManager : MonoBehaviour
{
    [Header("Map States")]
    public GameObject mapState1;
    public GameObject mapState2;
    public GameObject mapState3;

    private void Start()
    {
        int highestUnlockedLevel = PlayerPrefs.GetInt("HighestUnlockedLevel", 1);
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
            if (mapState3 != null) mapState3.SetActive(true);
        }
    }
}