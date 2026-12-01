using System;
using UnityEngine;

/// <summary>
/// 所有会受伤的单位的血量基类。
/// UI 只需要监听 HealthChanged，不要每帧轮询。
/// </summary>
public class CharacterStats : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth { get; private set; }

    public event Action<int, int> HealthChanged;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);
        NotifyHealthChanged();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || currentHealth <= 0)
        {
            return;
        }

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        NotifyHealthChanged();
    }

    protected void NotifyHealthChanged()
    {
        if (HealthChanged != null)
        {
            HealthChanged.Invoke(currentHealth, maxHealth);
        }
    }

    public virtual void Die()
    {
        Debug.Log(transform.name + " dead");
    }
}
