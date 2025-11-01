using UnityEngine;
using System;

/// <summary>
/// Sistema de vida para personagens e inimigos
/// Inclui dano, cura e morte
/// </summary>
public class HealthSystem : MonoBehaviour
{
    [Header("Configurações de Vida")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    [SerializeField] private bool invulnerable = false;
    
    [Header("Regeneração")]
    [SerializeField] private bool canRegenerate = false;
    [SerializeField] private float regenerationRate = 5f;
    [SerializeField] private float regenerationDelay = 3f;
    
    private float timeSinceLastDamage;
    
    // Eventos
    public event Action<float, float> OnHealthChanged; // currentHealth, maxHealth
    public event Action<float> OnDamageTaken; // damage amount
    public event Action<float> OnHealed; // heal amount
    public event Action OnDeath;
    
    void Awake()
    {
        currentHealth = maxHealth;
    }
    
    void Update()
    {
        if (canRegenerate && currentHealth < maxHealth)
        {
            timeSinceLastDamage += Time.deltaTime;
            
            if (timeSinceLastDamage >= regenerationDelay)
            {
                Heal(regenerationRate * Time.deltaTime);
            }
        }
    }
    
    public void TakeDamage(float damage)
    {
        if (invulnerable || currentHealth <= 0) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        
        timeSinceLastDamage = 0f;
        
        OnDamageTaken?.Invoke(damage);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    public void Heal(float amount)
    {
        if (currentHealth >= maxHealth) return;
        
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        
        OnHealed?.Invoke(amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    public void HealToFull()
    {
        float healAmount = maxHealth - currentHealth;
        currentHealth = maxHealth;
        
        OnHealed?.Invoke(healAmount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    private void Die()
    {
        OnDeath?.Invoke();
        // Adicione aqui lógica adicional de morte (animações, efeitos, etc.)
    }
    
    public void SetInvulnerable(bool state)
    {
        invulnerable = state;
    }
    
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    
    public float GetMaxHealth()
    {
        return maxHealth;
    }
    
    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }
    
    public bool IsAlive()
    {
        return currentHealth > 0;
    }
    
    public bool IsDead()
    {
        return currentHealth <= 0;
    }
    
    public void SetMaxHealth(float newMaxHealth)
    {
        maxHealth = newMaxHealth;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
