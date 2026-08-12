using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;

    private int currentHealth;
    private bool isDead = false;

    [Header("Game Over")]
    public GameObject gameOverPanel;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private void Start()
    {
        currentHealth = maxHealth;

        // Chỉ tắt PANEL Game Over
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        Debug.Log("❤️ Player HP: " + currentHealth);
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        Debug.Log(
            "💥 Player bị trừ " + damage +
            " HP | HP còn lại: " + currentHealth
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("💀 PLAYER ĐÃ CHẾT!");

        // =========================
        // TẮT PLAYER
        // =========================

        DisablePlayerControl();


        // =========================
        // HIỆN GAME OVER
        // =========================

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            Debug.Log("🎮 GAME OVER PANEL ĐÃ HIỆN!");
        }
        else
        {
            Debug.LogError(
                "❌ CHƯA GÁN GAME OVER PANEL VÀO PLAYER HEALTH!"
            );
        }


        // =========================
        // DỪNG GAME
        // =========================

        Time.timeScale = 0f;
    }

    private void DisablePlayerControl()
    {
        PlayerMovement movement =
            GetComponent<PlayerMovement>();

        if (movement != null)
        {
            movement.enabled = false;
        }

        PlayerRotation rotation =
            GetComponent<PlayerRotation>();

        if (rotation != null)
        {
            rotation.enabled = false;
        }
    }
}