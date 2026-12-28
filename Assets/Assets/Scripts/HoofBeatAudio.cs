using UnityEngine;
using UnityEngine.AI;

public class HoofbeatAudio : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip[] clops;
    [SerializeField] private float strideLength = 1.2f;

    private float distance;

    void Update()
    {
        float speed = agent.velocity.magnitude;
        if (speed < 0.2f || clops.Length == 0) return;

        distance += speed * Time.deltaTime;

        if (distance >= strideLength)
        {
            distance = 0f;
            source.pitch = Random.Range(0.9f, 1.1f);
            source.PlayOneShot(clops[Random.Range(0, clops.Length)]);
        }
    }
}