using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Ambush behavior that activates while the player is leading an animal.
// Phases while leading:
//   ClosingIn    - drift toward the player's blind spot
//   Intercepting - race to a point ahead on the player's path to the barn
//   Chasing      - short pursuit; the trigger collider lands the hit
// Any phase aborts if the player drops the lead (that is the escape).
// After a hit or an escaped chase the monster cools down before hunting again.
// Attach to the same GameObject as MonsterStalking and Monster.
[RequireComponent(typeof(MonsterStalking))]
[RequireComponent(typeof(NavMeshAgent))]
public class MonsterAmbush : MonoBehaviour
{
    private enum Phase { Idle, ClosingIn, Intercepting, Chasing, Cooldown }

    [Header("Scene references")]
    [Tooltip("Delivery destination. The monster will not ambush near it.")]
    [SerializeField] private Transform barn;
    [Tooltip("Found automatically if left empty.")]
    [SerializeField] private LeadController leadController;

    [Header("Closing in")]
    [SerializeField] private float closeInDuration = 4f;   // seconds before switching to intercept
    [SerializeField] private float closeInDistance = 5f;   // radius it tightens to around the player

    [Header("Intercepting")]
    [SerializeField] private float interceptLeadDistance = 12f; // how far ahead on the route it aims
    [SerializeField] private float chaseTriggerDistance = 3f;   // player this close -> chase starts

    [Header("Chasing")]
    [Tooltip("Must sit between the player's leading walk speed and sprint speed.")]
    [SerializeField] private float chaseSpeed = 5f;
    [SerializeField] private float escapeDistance = 14f;   // player outran it, give up

    [Header("Resetting")]
    [SerializeField] private float cooldownDuration = 18f; // quiet time after a hit or escape
    [SerializeField] private float barnSafeRadius = 10f;   // no ambush this close to the barn
    [SerializeField] private float animalRelocateDistance = 20f; // where the lost animal reappears
    [SerializeField] private float knockoutHold = 3f;      // eyelids stay shut this long (attack knockback is ~2.5s)

    private Phase phase = Phase.Idle;
    private MonsterStalking stalking;
    private NavMeshAgent agent;
    private Knockout knockout;
    private MonsterWeaponReaction weaponReaction;

    private float phaseStart;
    private float cooldownEnds;
    private float baseAgentSpeed;

    void Start()
    {
        stalking = GetComponent<MonsterStalking>();
        agent = GetComponent<NavMeshAgent>();
        knockout = FindFirstObjectByType<Knockout>(FindObjectsInactive.Include);
        weaponReaction = GetComponent<MonsterWeaponReaction>();
        baseAgentSpeed = agent.speed;

        if (leadController == null)
        {
            leadController = FindFirstObjectByType<LeadController>();
        }
    }

    void Update()
    {
        // Fleeing takes priority over all ambush phases.
        if (weaponReaction != null && weaponReaction.IsFleeing)
        {
            return;
        }

        switch (phase)
        {
            case Phase.Idle:
                if (leadController != null && leadController.IsLeading && !PlayerNearBarn())
                {
                    BeginClosingIn();
                }
                break;

            case Phase.ClosingIn:
                UpdateClosingIn();
                break;

            case Phase.Intercepting:
                UpdateIntercepting();
                break;

            case Phase.Chasing:
                UpdateChasing();
                break;

            case Phase.Cooldown:
                if (Time.time >= cooldownEnds)
                {
                    phase = Phase.Idle;
                }
                break;
        }
    }

    // ---- phases ----

    private void BeginClosingIn()
    {
        phase = Phase.ClosingIn;
        phaseStart = Time.time;
        // Take over movement so the stalking wander/teleport logic can't
        // pop us away in the middle of an ambush.
        stalking.StopFollowing();
        agent.speed = baseAgentSpeed;
    }

    private void UpdateClosingIn()
    {
        if (PlayerDroppedLead() || PlayerNearBarn())
        {
            QuietRevert();
            return;
        }

        // Tighten along our current bearing so the drift reads as natural,
        // ending up beside or behind the player rather than in their face.
        Vector3 playerPos = PlayerPos();
        Vector3 bearing = transform.position - playerPos;
        bearing.y = 0f;
        if (bearing.sqrMagnitude < 0.01f)
        {
            bearing = Vector3.back;
        }
        stalking.SetExternalGoal(playerPos + bearing.normalized * closeInDistance);

        if (Time.time - phaseStart >= closeInDuration)
        {
            phase = Phase.Intercepting;
        }
    }

    private void UpdateIntercepting()
    {
        if (PlayerDroppedLead() || PlayerNearBarn())
        {
            QuietRevert();
            return;
        }

        // Stand on a point ahead of the player, on their line toward the
        // barn. Recomputed every frame because the player keeps moving.
        Vector3 playerPos = PlayerPos();
        Vector3 toBarn = barn.position - playerPos;
        toBarn.y = 0f;
        stalking.SetExternalGoal(playerPos + toBarn.normalized * interceptLeadDistance);

        if (Vector3.Distance(transform.position, playerPos) <= chaseTriggerDistance)
        {
            phase = Phase.Chasing;
            agent.speed = chaseSpeed;
        }
    }

    private void UpdateChasing()
    {
        // The barn is sanctuary: a chase that reaches its edge aborts.
        if (PlayerNearBarn() || PlayerDroppedLead())
        {
            Escape();
            return;
        }

        stalking.SetExternalGoal(PlayerPos());

        if (Vector3.Distance(transform.position, PlayerPos()) >= escapeDistance)
        {
            Escape();
        }
        // The hit itself lands through MonsterStalking's trigger collider,
        // which calls Attack() and then NotifyHit() below.
    }

    // Called by MonsterStalking when its trigger touches the player.

    public void NotifyHit()
    {
        bool wasHunting = phase == Phase.ClosingIn || phase == Phase.Intercepting || phase == Phase.Chasing;
        BeginCooldown();

        // Any hit knocks the player out, so the screen always blacks out.
        // This used to sit below the early return, which meant a bump from the
        // disguised monster skipped the eyelids entirely.
        StartCoroutine(WakeAfterDelay());

        // The extra punishment (losing the animal) only applies when the player
        // was leading at the time; a disguised-phase bump stays light.
        if (!wasHunting || leadController == null || !leadController.IsLeading)
        {
            return;
        }

        // Release the animal (clears LeadController's current so IsLeading
        // does not stay stuck true) and throw it back out into the field.
        // Losing the animal is the real cost of getting caught.
        Leadable lost = leadController.ForceReleaseAnimal1();
        if (lost != null)
        {
            Vector2 offset = Random.onUnitCircle * animalRelocateDistance;
            lost.transform.position += new Vector3(offset.x, 0f, offset.y);
        }

        lost = leadController.ForceReleaseAnimal2();
        if (lost != null)
        {
            Vector2 offset = Random.onUnitCircle * animalRelocateDistance;
            lost.transform.position += new Vector3(offset.x, 0f, offset.y);
        }
    }

    // ---- helpers ----
    /// <summary>
    /// Cancels an active ambush when the monster 
    /// is scared away by a weapon
    /// </summary>
    public void InterruptForFleeing()
    {
        if (phase == Phase.ClosingIn ||
            phase == Phase.Intercepting ||
            phase == Phase.Chasing)
        {
            BeginCooldown();
        }
    }

    private void BeginCooldown()
    {
        phase = Phase.Cooldown;
        cooldownEnds = Time.time + cooldownDuration;
        stalking.ClearExternalGoal();
        stalking.StartFollowing();
        stalking.ResetWanderRadius();
        agent.speed = baseAgentSpeed;
    }

    // Player avoided the ambush without a fight: slip away silently so the
    // monster was "never there". No teleport, no cooldown - it can re-arm
    // the next time leading starts.
    private void QuietRevert()
    {
        phase = Phase.Idle;
        stalking.ClearExternalGoal();
        stalking.StartFollowing();
        agent.speed = baseAgentSpeed;
    }

    // Chase failed or the player dropped the lead mid-chase: vanish and
    // cool down, same reset the attack already uses.
    private void Escape()
    {
        Vector2 offset = Random.onUnitCircle * (interceptLeadDistance + 2f);
        transform.position = stalking.KeepOutOfBarn(PlayerPos() + new Vector3(offset.x, 0f, offset.y));
        BeginCooldown();
    }

    private bool PlayerDroppedLead()
    {
        return leadController == null || !leadController.IsLeading;
    }

    private bool PlayerNearBarn()
    {
        return barn != null && Vector3.Distance(PlayerPos(), barn.position) < barnSafeRadius;
    }

    private Vector3 PlayerPos()
    {
        return stalking.TrackedEntity.position;
    }

    private IEnumerator WakeAfterDelay()
    {
        if (knockout != null)
        {
            knockout.PassOut();
            yield return new WaitForSeconds(knockoutHold);
            knockout.WakeUp();
        }
        else
        {
            Debug.LogWarning("MonsterAmbush: no Knockout component found in the scene - blackout skipped. " +
                             "Check that the eyelid canvas is active and has the Knockout script.");
        }
    }

    public void SetBarnArea(Transform area)
    {
        barn = area;
    }

    public void SetLeadController(LeadController leadControl)
    {
        leadController = leadControl;
    }

    // ---------- Visualize the safe area ----------
    /*
    private void OnDrawGizmosSelected()
    {
        if (barn != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(barn.position, barnSafeRadius);
        }
    }
    */
}
