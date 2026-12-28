using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class PlayerStats : MonoBehaviour
{
    public event Action<int> OnHealthChanged;

    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    public int CurrentHealth => currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth = Mathf.Max(0, currentHealth - damage);
        OnHealthChanged?.Invoke(currentHealth);
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth);
    }


private void Update()
{
     //TESTING PURPOSES

    if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
    {
        TakeDamage(10);
    }
    
}

}