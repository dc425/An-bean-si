using UnityEngine;

public class GoldPickup : MonoBehaviour
{
    [SerializeField] private AudioClip pickupSound;
    [SerializeField, Range(0f, 1f)] private float volume = 0.8f;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            PlayerGold playerGold = other.GetComponent<PlayerGold>();

            if (playerGold != null)
            {
                collected = true;
                playerGold.AddGold(1);

                if (pickupSound != null)
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position, volume);

                Destroy(gameObject);
            }
        }
    }
}