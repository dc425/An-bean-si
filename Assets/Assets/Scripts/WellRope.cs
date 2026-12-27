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
        splashAudio.Play();
        interactionText.text = "You took the rope";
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