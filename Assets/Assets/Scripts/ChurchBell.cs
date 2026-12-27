using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ChurchBell : MonoBehaviour
{
    public DullahanAI dullahan;

    //Dullahan Investigate Point
    public Transform investigatePoint;   
    public AudioSource bellAudio;
    public BellSwing bellSwing;
    public TMP_Text interactionText;
    public float cooldown = 30f;

    private bool playerNearby;
    private float nextRingTime;

    public bool hasRope;
    public GameObject hangingRope;

    void Start()
    {
        hangingRope.SetActive(false);
    }
    
    void Update()
    {
        if (playerNearby && hasRope && Time.time >= nextRingTime &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            nextRingTime = Time.time + cooldown;
            bellAudio.Play();
            bellSwing.Swing();
            dullahan.Investigate(investigatePoint.position);
            interactionText.gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerNearby = true;
        interactionText.text = hasRope ? "Press E to ring the bell" : "The bell has no rope";
        if (hasRope) hangingRope.SetActive(true);
        interactionText.gameObject.SetActive(Time.time >= nextRingTime);
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerNearby = false;
        interactionText.gameObject.SetActive(false);
    }
}