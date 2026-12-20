using UnityEngine;
using UnityEngine.AI;

// Controls deer locomotion animations using actual movement speed.
[RequireComponent(typeof(Animator))]
public class DeerVisualController : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField, Min(0.01f)] private float referenceWalkSpeed = 1f;

    private Animator animator;
    private NavMeshAgent agent;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        agent = GetComponentInParent<NavMeshAgent>();
    }

    void Update()
    {
        float speed = 0f;

        // Read the actual movement of the deer or monster.
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            speed = agent.velocity.magnitude;
        }

        // Transition between standing and walking.
        animator.SetFloat("Speed", speed);

        // Match animation playback to movement speed.
        float walkSpeed = Mathf.Clamp(speed / referenceWalkSpeed, 0.25f, 3f);
        animator.SetFloat("WalkSpeed", walkSpeed);
    }
}
