using UnityEngine;

public class SlimeSlowObstacle : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DiscayaWalk player = collision.GetComponent<DiscayaWalk>();

            if (player != null)
            {
                player.ApplySlimeSlow();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DiscayaWalk player = collision.GetComponent<DiscayaWalk>();

            if (player != null)
            {
                player.RemoveSlimeSlow();
            }
        }
    }
}