using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class DullahanAI : MonoBehaviour
{
    public enum State
    {
        Idle,
        Wandering,
        Suspicious,
        Following,
        Chasing,
        Attacking,
        LosingInterest
    }

    [Header("References")]
    public Transform player;
    public LayerMask obstacleMask;       

    [Header("Audio")]
    public AudioSource stingerSource;
    public AudioClip chaseStinger;
    public float stingerCooldown = 15f;

    [Header("Heartbeat")]
    public AudioSource heartbeatSource;     
    [Range(0f, 1f)] public float heartbeatVolume = 0.5f;
    public float followPitch = 1f;
    public float chasePitch = 1.35f;        
    public float fadeSpeed = 0.5f;          

    [Header("Senses")]
    public float sightRange = 15f;
    [Range(0f, 360f)] public float viewAngle = 120f;
    public float hearingRange = 5f;         
    public float eyeHeight = 1.6f;

    [Header("Ranges")]
    public float chaseRange = 9f;
    public float attackRange = 2f;
    public float wanderRadius = 12f;

    [Header("Speeds")]
    public float wanderSpeed = 1.5f;
    public float followSpeed = 2.5f;
    public float chaseSpeed = 5f;

    [Header("Timings (seconds)")]
    public float idleTime = 3f;
    public float noticeTime = 1.5f;        
    public float loseSightTime = 3f;
    public float searchTime = 4f;
    public float attackCooldown = 1.5f;

    public State CurrentState { get; private set; }

    private NavMeshAgent agent;
    private Vector3 homePosition;
    private Vector3 lastKnownPosition;
    private float stateTimer;
    private float timeSinceSensed;
    private float suspicion;
    private float searchTimer;
    private float nextAttackTime;
    private float nextStingerTime;

    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        homePosition = transform.position;

        animator = GetComponentInChildren<Animator>();
        if (animator != null)
            animator.applyRootMotion = false;

        if (heartbeatSource != null)
        {
            heartbeatSource.loop = true;
            heartbeatSource.volume = 0f;
        }
        ChangeState(State.Idle);
    }

    void Update()
    {
        if (player == null)
            return;

        stateTimer += Time.deltaTime;

        float distance = Vector3.Distance(transform.position, player.position);
        bool sensed = CanSensePlayer(distance);

        if (sensed)
        {
            lastKnownPosition = player.position;
            timeSinceSensed = 0f;
        }
        else
        {
            timeSinceSensed += Time.deltaTime;
        }

        switch (CurrentState)
        {
            case State.Idle:           UpdateIdle(sensed); break;
            case State.Wandering:      UpdateWandering(sensed); break;
            case State.Suspicious:     UpdateSuspicious(sensed); break;
            case State.Following:      UpdateFollowing(sensed, distance); break;
            case State.Chasing:        UpdateChasing(distance); break;
            case State.Attacking:      UpdateAttacking(distance); break;
            case State.LosingInterest: UpdateLosingInterest(sensed); break;
        }

        UpdateHeartbeat();

        if (animator != null)
            animator.SetFloat("Speed", agent.velocity.magnitude, 0.1f, Time.deltaTime);
    }

    //Changing state 

    void ChangeState(State newState)
    {
        State previousState = CurrentState;
        CurrentState = newState;
        stateTimer = 0f;

        // One-off setup when a state begins
        switch (newState)
        {
            case State.Idle:
            case State.Attacking:
                agent.isStopped = true;
                break;

            case State.Suspicious:
                agent.isStopped = true;
                suspicion = 0f;
                break;

            case State.Wandering:
                if (TryGetWanderPoint(out Vector3 point))
                    MoveTo(point, wanderSpeed);
                else
                    ChangeState(State.Idle);
                break;

            case State.Following:
                MoveTo(lastKnownPosition, followSpeed);
                break;

            case State.Chasing:
                if (previousState != State.Attacking)
                    PlayStinger();
                MoveTo(lastKnownPosition, chaseSpeed);
                break;

            case State.LosingInterest:
                searchTimer = 0f;
                MoveTo(lastKnownPosition, followSpeed);
                break;
        }

        Debug.Log("Dullahan state: " + newState);
    }

    // ---------- State behaviour ----------

    void UpdateIdle(bool sensed)
    {
        if (sensed)
            ChangeState(State.Suspicious);
        else if (stateTimer >= idleTime)
            ChangeState(State.Wandering);
    }

    void UpdateWandering(bool sensed)
    {
        if (sensed)
            ChangeState(State.Suspicious);
        else if (HasArrived())
            ChangeState(State.Idle);
    }

    void UpdateSuspicious(bool sensed)
    {
        FaceTowards(lastKnownPosition);

        // Builds up while the player is sensed, drains while they are not
        suspicion += sensed ? Time.deltaTime : -Time.deltaTime;
        suspicion = Mathf.Max(suspicion, 0f);

        if (suspicion >= noticeTime)
            ChangeState(State.Following);
        else if (suspicion <= 0f && timeSinceSensed >= 2f)
            ChangeState(State.Wandering);
    }

    void UpdateFollowing(bool sensed, float distance)
    {
        agent.SetDestination(lastKnownPosition);

        if (sensed && distance <= chaseRange)
            ChangeState(State.Chasing);
        else if (timeSinceSensed >= loseSightTime)
            ChangeState(State.LosingInterest);
    }

    void UpdateChasing(float distance)
    {
        agent.SetDestination(lastKnownPosition);

        if (distance <= attackRange && timeSinceSensed <= 0f)
            ChangeState(State.Attacking);
        else if (timeSinceSensed >= loseSightTime)
            ChangeState(State.LosingInterest);
    }

    void UpdateAttacking(float distance)
    {
        FaceTowards(player.position);

        // Small buffer stops it flickering between Attacking and Chasing
        if (distance > attackRange * 1.2f)
        {
            ChangeState(State.Chasing);
            return;
        }

        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            EndScreen.Instance.Show("The Dullahan has taken you");
        }
    }

    void UpdateLosingInterest(bool sensed)
    {
        if (sensed)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            ChangeState(distance <= chaseRange ? State.Chasing : State.Following);
            return;
        }

        // Go to where the player was last seen, look around, then give up
        if (HasArrived())
        {
            searchTimer += Time.deltaTime;
            transform.Rotate(0f, 60f * Time.deltaTime, 0f);

            if (searchTimer >= searchTime)
                ChangeState(State.Wandering);
        }
        else if (stateTimer >= 40f)
        {
            ChangeState(State.Wandering);     
        }
    }

    public void Investigate(Vector3 position)
    {
        if (CurrentState == State.Chasing || CurrentState == State.Attacking)
            return;   

        lastKnownPosition = position;
        ChangeState(State.LosingInterest);
    }

    // ---------- Helpers ----------

    void UpdateHeartbeat()
    {
        if (heartbeatSource == null)
            return;

        bool chasing = CurrentState == State.Chasing || CurrentState == State.Attacking;
        bool beating = chasing || CurrentState == State.Following;

        float targetVolume = beating ? heartbeatVolume : 0f;
        heartbeatSource.volume = Mathf.MoveTowards(
            heartbeatSource.volume, targetVolume, fadeSpeed * Time.deltaTime);

        if (beating)
        {
            heartbeatSource.pitch = chasing ? chasePitch : followPitch;

            if (!heartbeatSource.isPlaying)
                heartbeatSource.Play();
        }
        else if (heartbeatSource.volume <= 0f)
        {
            heartbeatSource.Stop();
        }
    }

    void PlayStinger()
    {
        if (stingerSource == null || chaseStinger == null || Time.time < nextStingerTime)
            return;

        stingerSource.PlayOneShot(chaseStinger);
        nextStingerTime = Time.time + stingerCooldown;
    }

    bool CanSensePlayer(float distance)
    {
        if (distance <= hearingRange)
            return true;

        if (distance > sightRange)
            return false;

        Vector3 eyes = transform.position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up;

        if (Vector3.Angle(transform.forward, player.position - transform.position) > viewAngle / 2f)
            return false;

        // True if nothing on the obstacle layers is in the way
        return !Physics.Linecast(eyes, target, obstacleMask);
    }

    void MoveTo(Vector3 destination, float speed)
    {
        agent.speed = speed;
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    bool HasArrived()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f;
    }

    bool TryGetWanderPoint(out Vector3 result)
    {
        Vector3 random = homePosition + Random.insideUnitSphere * wanderRadius;

        if (NavMesh.SamplePosition(random, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }

        result = transform.position;
        return false;
    }

    void FaceTowards(Vector3 position)
    {
        Vector3 direction = position - transform.position;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                5f * Time.deltaTime
            );
        }
    }
}