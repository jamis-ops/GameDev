using UnityEngine;

public class Bag : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !collected)
        {
            collected = true;

            if (BagManager.instance != null)
            {
                BagManager.instance.CollectBag();
            }

            Destroy(gameObject);
        }
    }
}