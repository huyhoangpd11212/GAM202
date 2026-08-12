using UnityEngine;
using UnityEngine.UI;

public class PlayerHPBar : MonoBehaviour
{
    [Header("References")]
    public Slider slider;
    public PlayerHealth playerHealth;

    private void Start()
    {
        if (slider == null)
        {
            slider = GetComponentInChildren<Slider>();
        }

        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        if (playerHealth != null && slider != null)
        {
            slider.minValue = 0;
            slider.maxValue = playerHealth.MaxHealth;
            slider.value = playerHealth.CurrentHealth;
        }
    }

    private void Update()
    {
        if (playerHealth == null || slider == null)
            return;

        slider.maxValue = playerHealth.MaxHealth;
        slider.value = playerHealth.CurrentHealth;
    }
}