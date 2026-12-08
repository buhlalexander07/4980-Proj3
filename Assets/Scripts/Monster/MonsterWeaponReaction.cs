using UnityEngine;
using UnityEngine.AI;

// Handles weapon reaction and temporarily overrides
// normal monster behavior while fleeing.
[RequireComponent(typeof(MonsterStalking))]
[RequireComponent(typeof(NavMeshAgent))]

public class MonsterWeaponReaction : MonoBehaviour
{
    [Header("Fleeing")]
    [SerializeField] private float fleeDistance = 10f;
    [SerializeField] private float fleeDuration = 4f;
    [SerializeField] private float fleeSpeed = 5f;
    [SerializeField] private float fleeAngularSpeed = 360f;
    [SerializeField] private float fleeAcceleration = 6f;

    [Header("Gun")]
    [SerializeField] private float gunScareRadius = 15f; 

    private MonsterStalking stalking;
    private NavMeshAgent agent;
    private PitchforkController pitchforkController;
    private GunController gunController;
    private MonsterAmbush ambush;

    private float fleeEnds;
    private float previousSpeed;
    private float previousAngularSpeed;
    private float previousAcceleration;

    public bool IsFleeing { get; private set; }

    void Awake()
    {
        stalking = GetComponent<MonsterStalking>();
        agent = GetComponent<NavMeshAgent>();
        ambush = GetComponent<MonsterAmbush>();

        pitchforkController = stalking.TrackedEntity.GetComponent<PitchforkController>();
        gunController = stalking.TrackedEntity.GetComponent<GunController>();
    }

    void OnEnable()
    {
        pitchforkController.PokeHit += OnPokeHit;
        gunController.GunFired += OnGunFired;
    }

    void OnDisable()
    {
        pitchforkController.PokeHit -= OnPokeHit;
        gunController.GunFired -= OnGunFired;
    }

    void Update()
    {
        if (IsFleeing && Time.time >= fleeEnds)
        {
            StopFleeing();
        }
    }

    /// <summary>
    /// Checks whether this monster was poked by the player.
    /// </summary>
    private void OnPokeHit(Collider target)
    {
        if (target.GetComponentInParent<MonsterWeaponReaction>() == this)
        {
            StartFleeing(stalking.TrackedEntity.position);
        }
    }
    
    /// <summary>
    /// Scares this monster if a gunshot occurs withing hearing range.
    /// </summary>
    /// <param name="shotPosition"> The world position of the gunshot. </param>
    private void OnGunFired(Vector3 shotPosition)
    {
        if (Vector3.Distance(transform.position, shotPosition) <= gunScareRadius)
        {
            StartFleeing(shotPosition);
        }
    }

    /// <summary>
    /// Temporarily redirects the monster away from the threat.
    /// </summary>
    /// <param name="threatPosition"> The world position of the threat. </param>
    private void StartFleeing(Vector3 threatPosition)
    {
        // Interrupt any active ambush before preserving normal speed.
        if (!IsFleeing)
        {
            if (ambush != null)
            {
                ambush.InterruptForFleeing();
            }

            previousSpeed = agent.speed;
            previousAngularSpeed = agent.angularSpeed;
            previousAcceleration = agent.acceleration;
        }

        IsFleeing = true;
        fleeEnds = Time.time + fleeDuration;

        // Make fleeing more responsive than normal stalking.
        agent.speed = fleeSpeed;
        agent.angularSpeed = fleeAngularSpeed;
        agent.acceleration = fleeAcceleration;

        // Calculate a horizontal direction away from the threat.
        Vector3 direction = transform.position - threatPosition;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector3.back;
        }

        // Move away using the existing monster movement system.
        Vector3 fleePosition = transform.position + direction.normalized * fleeDistance;

        stalking.SetExternalGoal(fleePosition);
    }

    /// <summary>
    /// Ends fleeing and returns movement control to normal stalking.
    /// </summary>
    private void StopFleeing()
    {
        IsFleeing = false;

        // Restore the original movement settings.
        agent.speed = previousSpeed;
        agent.angularSpeed = previousAngularSpeed;
        agent.acceleration = previousAcceleration;

        stalking.ClearExternalGoal();
        stalking.ResetWanderRadius();
        stalking.StartFollowing();
    }
}
