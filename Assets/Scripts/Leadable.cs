using System;
using UnityEngine;

// Put this on anything the player can lead
// Handles leading state, movement, and notifications when leading starts or stops.
public class Leadable : MonoBehaviour
{
    //[SerializeField] float moveSpeed = 3.5f;     // animal walk speed
    [SerializeField] float stopDistance = 2f;    // how far behind the player it trails

    public bool isMonster = false;

    // Other components can observe when this animal starts or stops following.
    public event Action<Leadable> LeadingStarted;
    public event Action<Leadable> LeadingStopped;

    // Lets other components check whether this animal is currently being led
    public bool IsBeingLed => leader != null;

    // Lets visual systems access the transform of the current leader.
    public Transform Leader => leader;

    // Recovery is optional because monsters and other interactable objects
    // may use Leadable without being recoverable.
    private AnimalRecovery recovery;
    private WanderingAIComponent wanderingAI;

    Transform leader;      // set while being led, null when released
    bool attacking = false;

    /// <summary>
    /// Finds this object's optional recovery component so future interactions
    /// can check whether the animal has already been delivered
    /// </summary>
    private void Awake()
    {
        recovery = GetComponent<AnimalRecovery>();
        wanderingAI = GetComponent<WanderingAIComponent>();
    }

    /// <summary>
    /// Called when the player interacts with this animal to begin leading it.
    /// Monsters trigger their attack behavior instead of following the player.
    /// </summary>
    /// <param name="player"> The Transform of the player leading this animal. </param>
    public void StartLeading(Transform player)
    {
        if (isMonster)
        {
            // Once revealed, the monster attacks through its pursuit behavior
            // rather than through animal interaction.
            MonsterAmbush ambush = GetComponent<MonsterAmbush>();

            if (ambush != null && (ambush.IsRevealing || ambush.IsChasing))
            {
                return;
            }

            // Prevent monsters from attacking while fleeing.
            if (TryGetComponent<MonsterWeaponReaction>(out var reaction) && reaction.IsFleeing)
            {
                return;
            }

            // A monster "attacks" instead of being led.
            if (GetComponent<Monster>().Attack())
            {
                attacking = true;
            }

            return;
        }

        // avoid repeated start notifications for an animal already being led.
        if (leader != null)
        {
            return;
        }

        // begin following the player, then notify interested components
        leader = player;
        LeadingStarted?.Invoke(this);
    }

    /// <summary>
    /// Called when the player releases the animal.
    /// Stops following and notifies other components that leading has ended.
    /// </summary>
    public void StopLeading()
    {
        // Only announce a release if the animal was actually being led.
        bool wasBeingLed = leader != null;

        // Clear the current leader and preserve the existing attack reset.
        leader = null;
        attacking = false;

        // Other components can now check whether the animal was delivered.
        if (wasBeingLed)
        {
            LeadingStopped?.Invoke(this);
        }
    }

    void Update()
    {
        if (leader == null)
        {
            return;
        }

        // Follow behind stopDistance away.
        Vector3 target = leader.position - leader.forward * stopDistance;
        target.y = transform.position.y;

        wanderingAI.SetTarget(target);
    }
}

