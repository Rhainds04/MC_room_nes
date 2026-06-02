using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform[] patrolPoints;
    public float waitTime = 2f;
    public float walkSpeed = 10f;
    public float runSpeed = 15f;
    public float runThreshold = 7f;

    public Transform player;
    public float detectionRange = 15f;
    public float losePlayerRange = 20f;
    public float attackRange = 10f;
    public float fieldOfViewAngle = 100f;//in degrees


    public Camera PlayerCam;
    public Camera killCam;

    private int currentPoint = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    public Animator animator;

    private bool isChasing = false;
    private bool isAttacking = false;


    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponent<Animator>();

        agent.speed = walkSpeed;

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[0].position);
    }

    void Update()
    {
        if (patrolPoints.Length == 0) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (isChasing && distanceToPlayer <= attackRange)
        {
            isChasing = false;
            isAttacking = true;
        }
        else if (!isChasing && !isAttacking && CanSeeTarget())  
        {
            // Start chasing
            isChasing = true;
            isWaiting = false;
        }
        else if (isChasing && !isAttacking && distanceToPlayer >= losePlayerRange)
        {
            isChasing = false;
            ReturnToNearestPatrolPoint();
        }

        UpdateAction();
        UpdateAnimationStates();
    }

    void UpdateAction()
    {
        if (isChasing)
        {
            Debug.Log("chasing!!!");
            agent.speed = runSpeed;
            agent.SetDestination(player.position);
        }
        else if (isAttacking)
        {
            Debug.Log("attacking!!!");
            StartCoroutine(KillPlayer());
        }
        else
        {
            agent.speed = walkSpeed;
            //patrolling
            if (isWaiting)
            {
                waitTimer -= Time.deltaTime;
                if (waitTimer <= 0f)
                {
                    isWaiting = false;
                    NextPoint();
                }
            }
            else if (agent.remainingDistance < 0.5f && !agent.pathPending)
            {
                isWaiting = true;
                waitTimer = waitTime;
                agent.ResetPath(); // Stop the agent completely
            }
        }
    }
    void ReturnToNearestPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        int nearestPoint = 0;
        float shortestDistance = Vector3.Distance(transform.position, patrolPoints[0].position);

        for (int i = 1; i < patrolPoints.Length; i++)
        {
            float distance = Vector3.Distance(transform.position, patrolPoints[i].position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestPoint = i;
            }
        }

        currentPoint = nearestPoint;
        agent.SetDestination(patrolPoints[currentPoint].position);
    }

    private IEnumerator KillPlayer()
    {
        PlayerController.canPlayerWalk = false;
        PlayerController.canPlayerLook = false;

        PlayerCam.gameObject.SetActive(false);
        killCam.gameObject.SetActive(true);

        yield return new WaitForSeconds(3f);
    }

    void UpdateAnimationStates()
    {
        float currentSpeed = agent.velocity.magnitude;

        if (isAttacking)
        {
            animator.SetBool("isBiting", true);
        }

        if (currentSpeed > 0.1f && !isAttacking)
        {
            if (currentSpeed >= runThreshold)
            {
                animator.SetBool("isRunning", true);
                animator.SetBool("isWalking", false);
            }
            else
            {
                animator.SetBool("isWalking", true);
                animator.SetBool("isRunning", false);
            }
        }

    }

    private bool CanSeeTarget()
    {
        Vector3 eyePos = transform.position + Vector3.up * 1.8f;
        Vector3 directionToPlayer = (player.position - eyePos).normalized;

        float angle = Vector3.Angle(transform.forward, directionToPlayer);
        float distanceToPlayer = Vector3.Distance(eyePos, player.position);

        if (angle < fieldOfViewAngle / 2f)
        {
            if (distanceToPlayer <= detectionRange)
            {
                if (Physics.Raycast(eyePos, directionToPlayer, out RaycastHit hit, detectionRange))
                {
                    if (hit.transform.name == "Player") return true;
                }
            }
        }

        return false;
    }

    void NextPoint()
    {
        currentPoint = (currentPoint + 1) % patrolPoints.Length;
        agent.SetDestination(patrolPoints[currentPoint].position);
    }
}