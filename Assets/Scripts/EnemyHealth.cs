using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;

    private int currentHealth;
    private bool isDead = false;

    // Cho HP Bar đọc được HP
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;


    [Header("Death Effect")]
    public float flashTime = 0.1f;
    public int flashCount = 3;
    public float disappearDelay = 0.1f;

    private Renderer[] enemyRenderers;

    private EnemyAI enemyAI;
    private NavMeshAgent navMeshAgent;


    private void Start()
    {
        currentHealth = maxHealth;

        // Lấy tất cả Renderer của Enemy
        // và các object con
        enemyRenderers =
            GetComponentsInChildren<Renderer>();

        // Lấy Enemy AI
        enemyAI =
            GetComponent<EnemyAI>();

        // Lấy NavMeshAgent
        navMeshAgent =
            GetComponent<NavMeshAgent>();
    }


    // =====================================================
    // TAKE DAMAGE
    // =====================================================

    public void TakeDamage(int damage)
    {
        // Enemy đã chết thì không nhận damage
        if (isDead)
            return;


        // Trừ HP
        currentHealth -= damage;


        // Không cho HP âm
        if (currentHealth < 0)
            currentHealth = 0;


        Debug.Log(
            "💥 Enemy bị trừ "
            + damage
            + " HP | HP còn lại: "
            + currentHealth
        );


        // HP hết
        if (currentHealth <= 0)
        {
            Die();
        }
    }


    // =====================================================
    // DIE
    // =====================================================

    void Die()
    {
        if (isDead)
            return;


        isDead = true;


        Debug.Log(
            "💀 ENEMY ĐÃ CHẾT!"
        );


        // =========================
        // TẮT AI
        // =========================

        if (enemyAI != null)
        {
            enemyAI.enabled = false;
        }


        // =========================
        // DỪNG NAVMESH
        // =========================

        if (navMeshAgent != null)
        {
            if (navMeshAgent.isActiveAndEnabled)
            {
                navMeshAgent.isStopped = true;
            }

            navMeshAgent.enabled = false;
        }


        // =========================
        // CHẠY HIỆU ỨNG CHẾT
        // =========================

        StartCoroutine(
            DeathEffect()
        );
    }


    // =====================================================
    // DEATH EFFECT
    // =====================================================

    IEnumerator DeathEffect()
    {
        // Lóe / nhấp nháy
        for (int i = 0; i < flashCount; i++)
        {
            SetEnemyVisible(false);

            yield return new WaitForSeconds(
                flashTime
            );


            SetEnemyVisible(true);

            yield return new WaitForSeconds(
                flashTime
            );
        }


        // Chờ một chút
        yield return new WaitForSeconds(
            disappearDelay
        );


        // =========================
        // BIẾN MẤT
        // =========================

        gameObject.SetActive(false);
    }


    // =====================================================
    // SHOW / HIDE ENEMY
    // =====================================================

    void SetEnemyVisible(bool visible)
    {
        if (enemyRenderers == null)
            return;


        foreach (Renderer renderer in enemyRenderers)
        {
            if (renderer != null)
            {
                renderer.enabled = visible;
            }
        }
    }
}