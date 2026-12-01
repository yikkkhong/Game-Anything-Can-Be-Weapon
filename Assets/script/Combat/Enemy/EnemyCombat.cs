using UnityEngine;

/// <summary>
/// 敌人近战伤害。
/// </summary>
public class EnemyCombat : MonoBehaviour
{
    [SerializeField] private int baseDamage = 5;
    [SerializeField] private float attackSpeed = 2f;
    [SerializeField] private float attackCooldown = 2f;

    public ParticleSystem[] effect;

    private Animator animator;
    private EnemyStatus status;

    private void Start()
    {
        animator = GetComponent<Animator>();
        status = GetComponent<EnemyStatus>();
    }

    private void Update()
    {
        if (attackCooldown > 0f)
        {
            attackCooldown -= Time.deltaTime;
        }
    }

    public void AttackPlayer(CharacterStats playerHealth)
    {
        if (playerHealth == null || attackCooldown > 0f)
        {
            return;
        }

        if (status != null && status.IsFrozen)
        {
            return;
        }

        playerHealth.TakeDamage(CalculateDamage());
        attackCooldown = 1f / Mathf.Max(attackSpeed, 0.01f);

        if (gameObject.name == "Big boss weak")
        {
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            if (effect != null)
            {
                for (int i = 0; i < effect.Length; i++)
                {
                    if (effect[i] != null)
                    {
                        effect[i].Play();
                    }
                }
            }
        }
    }

    private int CalculateDamage()
    {
        return baseDamage;
    }
}
