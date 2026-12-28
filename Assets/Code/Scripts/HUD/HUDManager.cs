using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;

    private void OnEnable()
    {
        if (playerStats != null)
        {
            playerStats.OnHealthChanged += UpdateHealth;
            UpdateHealth(playerStats.CurrentHealth);
        }
    }

    private void OnDisable()
    {
        if (playerStats != null)
        {
            playerStats.OnHealthChanged -= UpdateHealth;
        }
    }

    private void UpdateHealth(int currentHealth)
    {
        healthSlider.value = currentHealth;
        healthText.text = currentHealth + " / 100";
    }
}