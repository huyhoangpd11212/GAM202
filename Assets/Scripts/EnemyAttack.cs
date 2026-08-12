using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack")]
    public int attackDamage = 20;
    public float attackCooldown = 0.5f;
    public float attackRange = 1.8f;

    [Header("References")]
    public Animator animator;
    public Transform player;

    private float lastAttackTime = -999f;

    private void Start()
    {
        // Nếu chưa kéo Player vào Inspector
        // thì tự tìm Player
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void Update()
    {
        if (player == null)
            return;

        // Khoảng cách giữa Enemy và Player
        float distance =
            Vector3.Distance(transform.position, player.position);

        // Chỉ đánh khi đủ gần
        if (distance <= attackRange)
        {
            Attack();
        }
    }

    void Attack()
    {
        // Chưa đủ 0.5 giây thì không đánh
        if (Time.time - lastAttackTime < attackCooldown)
            return;

        lastAttackTime = Time.time;

        Debug.Log("⚔️ ENEMY TẤN CÔNG PLAYER!");

        // Chạy animation Attack
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        // Gây damage
        DoDamage();
    }

    void DoDamage()
    {
        Vector3 origin =
            transform.position + Vector3.up * 1f;

        RaycastHit hit;

        if (Physics.Raycast(
            origin,
            transform.forward,
            out hit,
            attackRange))
        {
            PlayerHealth playerHealth =
                hit.collider.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);

                Debug.Log(
                    "🩸 Enemy đánh trúng Player! -" +
                    attackDamage +
                    " HP"
                );
            }
        }

        // Hiện Raycast trong Scene
        Debug.DrawRay(
            origin,
            transform.forward * attackRange,
            Color.red,
            0.5f
        );
    }
}