using UnityEngine;

public class RopePickup : MonoBehaviour
{
    public ChurchBell bell;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        bell.hasRope = true;
        gameObject.SetActive(false);
    }
}