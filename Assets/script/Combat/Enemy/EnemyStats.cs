using UnityEngine;

/// <summary>
/// 敌人血量与血条。
/// </summary>
public class EnemyStats : CharacterStats
{
    public HealthBar healthBar;

    private void Start()
    {
        HealthChanged += OnHealthChanged;

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }

        OnHealthChanged(currentHealth, maxHealth);
    }

    private void OnDestroy()
    {
        HealthChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(int current, int max)
    {
        if (healthBar != null)
        {
            healthBar.SetHealth(current);
        }
    }

    public override void Die()
    {
        base.Die();
        Destroy(gameObject);
    }
}
