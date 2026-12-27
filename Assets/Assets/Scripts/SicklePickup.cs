using UnityEngine;

public class SicklePickup : MonoBehaviour
{
    public WellRope well;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        well.hasSickle = true;
        gameObject.SetActive(false);
    }
}