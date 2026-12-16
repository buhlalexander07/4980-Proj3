using UnityEngine;
using UnityEngine.AI;

public class RealDeerWandering : AnimalImitator
{
    [Header("Wandering Params")]
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float wanderChance = 0.1f;

    private NavMeshAgent agent;
    private bool goalUpdated = false;
    private bool canMove = true;

    private Vector3 goalPos;
    private Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (GetComponent<Animator>())
        {
            animator = GetComponent<Animator>();
        }
    }

    void FixedUpdate()
    {   
        if ((trackedObject.transform.position - transform.position).magnitude > wanderRadius)
        {
            Vector2 randomOffset = Random.insideUnitCircle * wanderRadius;
            transform.position = trackedObject.transform.position + new Vector3(randomOffset.x, 0, randomOffset.y);
            goalPos = transform.position;
            goalUpdated = true;
        }
        else if (Random.Range(0f, 1f) <= wanderChance)
        {
            Vector2 randomOffset = Random.insideUnitCircle * wanderRadius;
            goalPos = trackedObject.transform.position + new Vector3(randomOffset.x, 0, randomOffset.y);
            goalUpdated = true;
        } 

        if (goalUpdated)
        {
            agent.destination = goalPos;
            goalUpdated = false;
        }

        if (canMove && animator)
        {
            animator.SetBool("isWalking", true);
        }
    }
    public void StartMoving()
    {
        agent.isStopped = false;
    }

    public void StopMoving()
    {
        agent.isStopped = true;
    }

    public void SetWanderRadius(float newRadius)
    {
        wanderRadius = newRadius;
    }

    public void SetWanderChance(float newChance)
    {
        wanderChance = newChance;
    }
}
