using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 玩家血量与低血量 UI。
/// </summary>
public class PlayerStats : CharacterStats
{
    public HealthBar healthBar;
    public Image lowHealthShow;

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

        if (lowHealthShow != null)
        {
            lowHealthShow.gameObject.SetActive(current <= 30);
        }
    }

    public override void Die()
    {
        base.Die();
        Debug.Log("玩家死亡");
    }
}
