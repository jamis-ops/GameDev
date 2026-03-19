using UnityEngine;

public class PlaySirenAfterCountdown : MonoBehaviour
{
    public AudioSource sirenSound;

    public void StartSiren()
    {
        sirenSound.Play();
    }
}