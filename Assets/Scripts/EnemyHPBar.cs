using UnityEngine;
using UnityEngine.UI;

public class EnemyHPBar : MonoBehaviour
{
    [Header("References")]
    public Slider slider;
    public EnemyHealth enemyHealth;

    [Header("Camera")]
    public Camera mainCamera;

    private void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (slider == null)
            slider = GetComponentInChildren<Slider>();

        if (enemyHealth == null)
            enemyHealth = GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null)
        {
            slider.maxValue = enemyHealth.MaxHealth;
            slider.value = enemyHealth.CurrentHealth;
        }
    }

    private void Update()
    {
        if (enemyHealth == null)
            return;

        // Cập nhật thanh máu
        slider.maxValue = enemyHealth.MaxHealth;
        slider.value = enemyHealth.CurrentHealth;

        // Thanh HP luôn quay về phía camera
        if (mainCamera != null)
        {
            transform.LookAt(
                transform.position + mainCamera.transform.rotation * Vector3.forward,
                mainCamera.transform.rotation * Vector3.up
            );
        }

        // Nếu Enemy chết thì tắt thanh HP
        if (enemyHealth.CurrentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}