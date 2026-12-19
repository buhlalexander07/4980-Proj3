using UnityEngine;
using UnityEngine.AI;

// Controls the Shapeshifter's locomotion animations
// using the existing monster's movement speed.
[RequireComponent(typeof(Animator))]
public class ShapeshifterVisualController : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField, Min(0.01f)] private float referenceCrawlSpeed = 1.8f;

    private Animator animator;
    private NavMeshAgent agent;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        agent = GetComponentInParent<NavMeshAgent>();

        // Align the imported model with the agent's forward direction.
        if (agent != null)
        {
            transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }
    }

    void Update()
    {
        float speed = 0f;

        // Read actual movement when attached to an active navigation agent.
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            speed = agent.velocity.magnitude;
        }

        // Control the transition between Idle and Crawl.
        animator.SetFloat("Speed", speed);

        // Match the crawling animation to the monster's movement speed.
        float crawlSpeed = Mathf.Clamp(speed / referenceCrawlSpeed, 0.6f, 3f);
        animator.SetFloat("CrawlSpeed", crawlSpeed);
    }
}
