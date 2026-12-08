using UnityEngine;
using UnityEngine.AI;

public class MonsterStalking : MonsterTransform
{
    [SerializeField] private GameObject trackedObject;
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
        
        if (following) {

            // Tracking player (or other assigned object) and is OUTSIDE near radius
            if ((trackedObject.transform.position - transform.position).magnitude > wanderRadius)
            {
                Vector2 randomOffset = Random.onUnitCircle * (wanderRadius / 2);
                goalPos = trackedObject.transform.position + new Vector3(randomOffset.x, 0, randomOffset.y);
                goalUpdated = true;
            }

            // Tracking player (or other assigned object) and is INSIDE near radius
            else
            {
                if (Random.Range(0f, 1f) <= wanderChance)
                {
                    Vector2 randomOffset = Random.insideUnitCircle * activeRadius;
                    goalPos = trackedObject.transform.position + new Vector3(randomOffset.x, 0, randomOffset.y);
                    goalUpdated = true;
                } 
            }

            // Radius shrink timer only increments while monster is following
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

        if (canMove && animator)
        {
            animator.SetBool("isWalking", true);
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
        if (other.tag == "Player")
        {
            Vector2 randomOffset = Random.insideUnitCircle * wanderRadius;
            activeRadius = wanderRadius;

            attackBehavior.Attack();
            
            transform.position = new Vector3(randomOffset.x, 0, randomOffset.y);
            goalPos = transform.position;
            goalUpdated = true;
            StopFollowing();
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
