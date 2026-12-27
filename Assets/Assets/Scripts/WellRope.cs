using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class WellRope : MonoBehaviour
{
    public ChurchBell bell;
    public GameObject ropeModel;
    public AudioSource splashAudio;
    public TMP_Text interactionText;
    public bool hasSickle;
    public Transform bucket;

    private bool playerNearby;
    private bool taken;

    void Update()
    {
        if (!playerNearby || taken || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (!hasSickle)
        {
            interactionText.text = "Too tight to untie. Something sharp could cut it.";
            return;
        }

        taken = true;
        bell.hasRope = true;
        ropeModel.SetActive(false);
        StartCoroutine(DropBucket());
        interactionText.text = "You took the rope";
    }

    System.Collections.IEnumerator DropBucket()
    {
        float speed = 0f;
        float fallen = 0f;

        while (fallen < 4f)
        {
            speed += 9.81f * Time.deltaTime;
            float step = speed * Time.deltaTime;
            bucket.position += Vector3.down * step;
            fallen += step;
            yield return null;
        }

        bucket.gameObject.SetActive(false);
        splashAudio.Play();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || taken) return;

        playerNearby = true;
        interactionText.text = hasSickle ? "Press E to cut the rope" : "Press E to take the rope";
        interactionText.gameObject.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerNearby = false;
        interactionText.gameObject.SetActive(false);
    }
}