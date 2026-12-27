using UnityEngine;

public class BellSwing : MonoBehaviour
{
    public float angle = 30f;
    public float speed = 4f;
    public float duration = 5f;

    private float timeLeft;
    private Quaternion startRotation;

    void Start() => startRotation = transform.localRotation;

    public void Swing() => timeLeft = duration;

    void Update()
    {
        if (timeLeft <= 0f) return;

        timeLeft = Mathf.Max(timeLeft - Time.deltaTime, 0f);
        float swing = Mathf.Sin((duration - timeLeft) * speed) * angle * (timeLeft / duration);
        transform.localRotation = startRotation * Quaternion.Euler(swing, 0f, 0f);
    }
}