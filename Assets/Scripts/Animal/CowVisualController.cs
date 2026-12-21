using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Controls cow locomotion animations using actual movement speed.
/// </summary>
[RequireComponent(typeof(Animator))]
public class CowVisualController : MonoBehaviour
{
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
        bool isWalking = false;

        // Determine whether the parent monster is moving.
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            isWalking = agent.velocity.sqrMagnitude > 0.01f;
        }

        // Transition between idle and walking animations.
        animator.SetBool("isWalking", isWalking);
    }
}
