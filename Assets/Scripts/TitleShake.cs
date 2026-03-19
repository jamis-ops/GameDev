using UnityEngine;

public class TitleShake : MonoBehaviour
{
    public float shakeAmount = 0.03f;
    public float shakeSpeed = 18f;

    private Vector3 originalPos;

    private void Start()
    {
        originalPos = transform.position;
    }

    private void Update()
    {
        float x = Mathf.Sin(Time.time * shakeSpeed) * shakeAmount;
        transform.position = originalPos + new Vector3(x, 0f, 0f);
    }
}