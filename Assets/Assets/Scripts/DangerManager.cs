
using UnityEngine;

public class DangerManager : MonoBehaviour
{
    public AudioSource cryingAudio;

    public float dangerLevel = 0f;
    public float dangerIncreaseSpeed = 20f;
    public float dangerDecreaseSpeed = 30f;

    public float minGap = 2f;     
    public float maxGap = 10f;    
    private float silenceTimer;

    private bool playerInside = false;

    void Update()
    {
        // Increase danger inside the zone
        if (playerInside)
        {
            dangerLevel += dangerIncreaseSpeed * Time.deltaTime;
        }
        else
        {
            dangerLevel -= dangerDecreaseSpeed * Time.deltaTime;
        }

        // Keep danger between 0 and 100
        dangerLevel = Mathf.Clamp(dangerLevel, 0f, 100f);

        // Adjust crying volume
        cryingAudio.volume = dangerLevel / 100f;

        // Start and stop crying
        if (dangerLevel <= 0f)
        {
            cryingAudio.Stop();
            silenceTimer = 0f;
        }
        else if (!cryingAudio.isPlaying)
        {
            silenceTimer -= Time.deltaTime;

            if (silenceTimer <= 0f)
            {
                cryingAudio.pitch = Random.Range(0.92f, 1.05f);
                cryingAudio.Play();

                float gap = Mathf.Lerp(maxGap, minGap, dangerLevel / 100f);
                silenceTimer = gap * Random.Range(0.8f, 1.2f);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}
