using UnityEngine;
using UnityEngine.AI;

public class MonsterStalking : AnimalImitator
{
    [Header("Barn safe zone")]
    [SerializeField] private Transform barn;
    [SerializeField] private float barnSafeRadius = 10f;
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float wanderChance = 0.1f;
    [SerializeField] private float wanderRadiusShrinkRate = 5f;
    [SerializeField] private float barnRetreatDistance = 8f;

    private bool retreatingFromBarn;

    private NavMeshAgent agent;
    private bool goalUpdated = false;
    private bool canMove = true;
    private bool following = true;
    [SerializeField] private float activeRadius;
    private float counter;

    [Header("Post-attack recovery")]
    [Tooltip("Seconds after an attack before the trigger can hit the player again.")]
    [SerializeField] private float attackGracePeriod = 4f;
    private float nextAttackAllowedTime = -999f;

    private Vector3 goalPos;
    private Animator animator;
    private Monster attackBehavior;
    private MonsterWeaponReaction weaponReaction;

    // ---- Ambush hooks -----------------------------------------------------
    // MonsterAmbush (same GameObject) sets an external goal while the player
    // is leading an animal. While ambushDriving is true, the wander and
    // teleport logic stands down completely so it cannot fight the ambush's
    // intercept path or pop the monster away mid-chase.
    private bool ambushDriving = false;
    private Vector3 ambushGoal;
    private const float goalRepathDistance = 0.5f; // don't re-path on tiny goal moves
    // -----------------------------------------------------------------------

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (GetComponent<Animator>())
        {
            animator = GetComponent<Animator>();
        }
        attackBehavior = GetComponent<Monster>();
        weaponReaction = GetComponent<MonsterWeaponReaction>();
        activeRadius = wanderRadius;
    }

    void FixedUpdate()
    {
        // While the ambusher is steering, only keep the walk animation
        // honest; every destination comes from SetExternalGoal.
        if (ambushDriving)
        {
            retreatingFromBarn = false;

            if (canMove && animator)
            {
                animator.SetBool("isAngry", false);
            }
            return;
        }

        if (following && TrackedInSanctuary())
        {
            // Sanctuary should reset aggression instead of building it.
            ResetWanderRadius();

            // Retreat once instead of repeatedly choosing destinations
            // around the barn entrance.
            if (!retreatingFromBarn)
            {
                retreatingFromBarn = true;
                RetreatFromBarn();
            }

            return;
        }

        // Allow retreat the next time the player enters sanctuary.
        retreatingFromBarn = false;

        if (following)
        {

            // Tracking player (or other assigned object) and is OUTSIDE near radius
            if ((trackedObject.transform.position - transform.position).magnitude > wanderRadius)
            {
                Vector2 randomOffset = Random.onUnitCircle * (wanderRadius / 2);
                goalPos = KeepOutOfBarn(trackedObject.transform.position + new Vector3(randomOffset.x, 0, randomOffset.y));
                goalUpdated = true;
            }

            // Tracking player (or other assigned object) and is INSIDE near radius
            else
            {
                if (Random.Range(0f, 1f) <= wanderChance)
                {
                    Vector2 randomOffset = Random.insideUnitCircle * activeRadius;
                    goalPos = KeepOutOfBarn(trackedObject.transform.position + new Vector3(randomOffset.x, 0, randomOffset.y));
                    goalUpdated = true;
                }
            }

            // Radius shrink timer only increments while monster is following
            // (and not ambushing - the ambush handles its own closing-in).
            counter += Time.fixedDeltaTime;
        }

        // Not tracking, random wander
        else
        {
            if (Random.Range(0f, 1f) <= wanderChance)
            {
                Vector2 randomOffset = Random.insideUnitCircle * activeRadius;
                goalPos = transform.position + new Vector3(randomOffset.x, 0, randomOffset.y);
                goalUpdated = true;
            }
        }

        if (goalUpdated)
        {
            agent.destination = goalPos;
            goalUpdated = false;
        }

        if (counter >= wanderRadiusShrinkRate)
        {
            if (activeRadius > 0)
            {
                activeRadius -= 1f;
            }
            else
            {
                activeRadius = 0;
            }
            counter = 0;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Prevent contact attacks while fleeing.
        if (weaponReaction != null && weaponReaction.IsFleeing)
        {
            return;
        }

        // Do not attack the player inside the barn sanctuary.
        if (TrackedInSanctuary())
        {
            return;
        }

        if (other.tag == "Player" && Time.time >= nextAttackAllowedTime)
        {
            MonsterAmbush ambush = GetComponent<MonsterAmbush>();

            // Monsters with an ambush controller must commit to
            // pursuit before they can perform a counter attack.
            if (ambush != null && !ambush.IsChasing)
            {
                return;
            }

            float blackoutHold = ambush != null ? ambush.KnockoutHold : 3f;

            // Apply further consequences only after a successful attack.
            if (!attackBehavior.Attack(blackoutHold))
            {
                return;
            }

            nextAttackAllowedTime = Time.time + attackGracePeriod;

            // Teleport away RELATIVE TO THE PLAYER. onUnitCircle (not
            // insideUnitCircle) guarantees the offset is ALWAYS the full
            // distance, so it can never land 1m away and instantly re-hit.
            Vector2 randomOffset = Random.onUnitCircle * (wanderRadius * 1.5f);
            activeRadius = wanderRadius;

            transform.position = KeepOutOfBarn(trackedObject.transform.position + new Vector3(randomOffset.x, 0f, randomOffset.y));
            goalPos = transform.position;
            goalUpdated = true;
            StopFollowing();

            // Notify MonsterAmbush LAST so its cooldown handler can re-enable
            // following after the StopFollowing() call above.
            ambush?.NotifyHit();
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        MonsterAmbush ambush = GetComponent<MonsterAmbush>();

        if (ambush != null && ambush.IsChasing)
        {
            OnTriggerEnter(other);
        }
    }

    // ---- Ambush API (called by MonsterAmbush) -----------------------------

    // Lets MonsterAmbush drive movement. Re-paths only when the goal moved
    // far enough to matter, so the agent isn't re-steered every frame.
    public void SetExternalGoal(Vector3 position)
    {
        ambushDriving = true;
        position = KeepOutOfBarn(position);
        if (ambushGoal.sqrMagnitude < 0.0001f || Vector3.Distance(ambushGoal, position) > goalRepathDistance)
        {
            ambushGoal = position;
            agent.destination = position;
        }
    }

    /// <summary>
    /// Suspends normal stalking and holds the monster stationary
    /// during its reveal phase.
    /// </summary>
    public void HoldPosition()
    {
        ambushDriving = true;
        ambushGoal = Vector3.zero;
        goalUpdated = false;

        agent.isStopped = true;
        agent.ResetPath();
        agent.velocity = Vector3.zero;
    }

    // True when the tracked player is inside the barn safe radius.
    bool TrackedInSanctuary()
    {
        if (barn == null)
        {
            return false;
        }
        Vector3 d = trackedObject.transform.position - barn.position;
        d.y = 0f;
        return d.magnitude < barnSafeRadius;
    }

    private void RetreatFromBarn()
    {
        Vector3 direction = transform.position - barn.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector3.back;
        }

        float retreatRadius = barnSafeRadius + barnRetreatDistance;

        // Discard any remaining pursuit destination.
        agent.ResetPath();
        goalUpdated = false;

        // No additional retreat is needed if already far enough away.
        if (direction.magnitude >= retreatRadius)
        {
            return;
        }

        Vector3 destination = barn.position + direction.normalized * retreatRadius;

        // Find a nearby walkable destination.
        if (NavMesh.SamplePosition(destination, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            Vector3 fromBarn = hit.position - barn.position;
            fromBarn.y = 0f;

            if (fromBarn.magnitude > barnSafeRadius)
            {
                agent.SetDestination(hit.position);
            }
        }
    }

    // Keeps the monster out of the barn's safe radius. Any goal (or
    // teleport landing spot) inside the radius is pushed to its edge.
    public Vector3 KeepOutOfBarn(Vector3 position)
    {
        if (barn == null)
        {
            return position;
        }
        Vector3 fromBarn = position - barn.position;
        fromBarn.y = 0f;
        if (fromBarn.magnitude < barnSafeRadius)
        {
            Vector3 dir = fromBarn.sqrMagnitude < 0.0001f ? Vector3.back : fromBarn.normalized;
            position = barn.position + dir * barnSafeRadius;
        }
        return position;
    }

    // Returns movement control to the normal wander logic.
    public void ClearExternalGoal()
    {
        ambushDriving = false;
        ambushGoal = Vector3.zero;
    }

    // Re-opens the wander orbit after an ambush (same reset an attack uses).
    public void ResetWanderRadius()
    {
        activeRadius = wanderRadius;
        counter = 0f;
    }

    // Entity this stalker tracks (the player). MonsterAmbush reads the
    // player's position through this instead of holding its own reference.
    public Transform TrackedEntity => trackedObject.transform;

    // -----------------------------------------------------------------------

    public void StartMoving()
    {
        agent.isStopped = false;
    }

    public void StopMoving()
    {
        agent.isStopped = true;
    }

    public void StartFollowing()
    {
        following = true;
    }

    public void StopFollowing()
    {
        following = false;
    }

    public void SetBarnArea(Transform area)
    {
        barn = area;
    }
}
