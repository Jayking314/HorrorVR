
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Animator animator;

    [Header("AI Settings")]
    public float chaseDistance = 10f;
    public float jumpscareDistance = 2f;
    public float walkSpeedThreshold = 0.1f;
    public float runSpeedThreshold = 3f;

    private NavMeshAgent agent;
    private bool hasJumpScared = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void Update()
    {
        if (player == null || agent == null)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        HandleMovement(distance);
        HandleAnimations(distance);
    }

    void HandleMovement(float distance)
    {
        if (distance <= jumpscareDistance)
        {
            agent.isStopped = true;

            if (!hasJumpScared)
            {
                hasJumpScared = true;
                animator.SetTrigger("JumpScare");
            }
        }
        else if (distance < chaseDistance)
        {
            hasJumpScared = false;
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
        }
    }

    void HandleAnimations(float distance)
    {
        if (animator == null)
        {
            return;
        }

        float speed = agent.velocity.magnitude;

        animator.SetFloat("Speed", speed);

        if (distance <= jumpscareDistance)
        {
            animator.SetBool("IsIdle", false);
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsRunning", false);
            animator.SetBool("IsAttacking", true);
        }
        else if (speed <= walkSpeedThreshold)
        {
            animator.SetBool("IsIdle", true);
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsRunning", false);
            animator.SetBool("IsAttacking", false);
        }
        else if (speed < runSpeedThreshold)
        {
            animator.SetBool("IsIdle", false);
            animator.SetBool("IsWalking", true);
            animator.SetBool("IsRunning", false);
            animator.SetBool("IsAttacking", false);
        }
        else
        {
            animator.SetBool("IsIdle", false);
            animator.SetBool("IsWalking", false);
            animator.SetBool("IsRunning", true);
            animator.SetBool("IsAttacking", false);
        }
    }
}