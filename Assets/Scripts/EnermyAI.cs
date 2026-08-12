using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Detection")]
    public float detectionRange = 10f;

    [Header("Attack")]
    public float attackRange = 2f;

    [Header("Movement")]
    public float chaseSpeed = 3.5f;

    private NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.speed = chaseSpeed;
        agent.stoppingDistance = attackRange - 0.2f;
    }

    private void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // Player quá xa
        if (distance > detectionRange)
        {
            agent.isStopped = true;
            return;
        }

        // Player đủ gần để đánh
        if (distance <= attackRange)
        {
            agent.isStopped = true;
            LookAtPlayer();
            return;
        }

        // Player nằm trong vùng phát hiện
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    private void LookAtPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            10f * Time.deltaTime
        );
    }
}