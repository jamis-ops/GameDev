using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CountdownTimer : MonoBehaviour
{
    public Image countdownImage;

    public Sprite three;
    public Sprite two;
    public Sprite one;
    public Sprite go;

    public float countdownDelay = 1f;

    private AudioSource audioSource;
    private bool hasStarted = false;

    void Start()
    {
        if (hasStarted) return; // prevent running twice
        hasStarted = true;

        audioSource = GetComponent<AudioSource>();

        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        countdownImage.sprite = three;
        PlaySound();
        yield return new WaitForSeconds(countdownDelay);

        countdownImage.sprite = two;
        PlaySound();
        yield return new WaitForSeconds(countdownDelay);

        countdownImage.sprite = one;
        PlaySound();
        yield return new WaitForSeconds(countdownDelay);

        audioSource.Stop();

        countdownImage.sprite = go;
        yield return new WaitForSeconds(countdownDelay);

        countdownImage.gameObject.SetActive(false);
    }

    void PlaySound()
    {
        if (audioSource == null) return;

        audioSource.Stop();
        audioSource.PlayOneShot(audioSource.clip);
    }
}