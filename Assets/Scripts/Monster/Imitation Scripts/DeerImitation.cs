using UnityEngine;
using UnityEngine.AI;

public class DeerImitation : AnimalImitator
{
    [Header("Wandering Params")]
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float wanderChance = 0.1f;
    [SerializeField] private float wanderRadiusShrinkRate = 5f;

    private NavMeshAgent agent;
    private bool goalUpdated = false;
    private bool canMove = true;
    private bool following = true;
    [SerializeField] private float activeRadius;
    private float counter;

    private Vector3 goalPos;
    private Animator animator;
    private Monster attackBehavior;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (GetComponent<Animator>())
        {
            animator = GetComponent<Animator>();
        }
        attackBehavior = GetComponent<Monster>();
        activeRadius = wanderRadius;
    }

    void FixedUpdate()
    {   
        if (following && (trackedObject.transform.position - transform.position).magnitude > wanderRadius)
        {
            Vector2 randomOffset = Random.onUnitCircle * (wanderRadius / 2);
            transform.position = trackedObject.transform.position + new Vector3(randomOffset.x, 0, randomOffset.y);
            goalPos = transform.position;
            goalUpdated = true;
        }

        else if (Random.Range(0f, 1f) <= wanderChance)
        {
            Vector2 randomOffset = Random.insideUnitCircle * activeRadius;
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
        counter += Time.fixedDeltaTime;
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
        if (other.tag == "Player")
        {
            Vector2 randomOffset = Random.onUnitCircle * (wanderRadius / 2);
            activeRadius = wanderRadius;

            // attackBehavior.Attack();
            GetComponentInParent<MonsterController>()?.ChangeForm();
            
            transform.position = trackedObject.transform.position + new Vector3(randomOffset.x, 0, randomOffset.y);
            goalPos = transform.position;
            goalUpdated = true;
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

    public void StartFollowing()
    {
        following = true;
    }

    public void StopFollowing()
    {
        following = false;
    }
}
