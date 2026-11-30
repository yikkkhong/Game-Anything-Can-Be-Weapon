using System.Collections;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField] private int baseDamage = 5;
    [SerializeField] private float attackSpeed = 2f;
    [SerializeField] private float attackCooldown = 2f;

    private float lastAttackTime;

    Animator animator;
    public ParticleSystem[] effect;

    private void Start()
    {
        animator = GetComponent<Animator>();
        //effect.SetActive(false);
    }

    private void Update()
    {
        attackCooldown -= Time.deltaTime;
//        GameObject player = GameObject.FindGameObjectWithTag("Player");
  //      if (player != null)
    //    {
      //      float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        //    if (distanceToPlayer <= attackRange)
          //  {
            //    CharacterStats playerHealth = player.GetComponent<CharacterStats>();
              //  if (playerHealth != null)
                //{
                  //  AttackPlayer(playerHealth);
//                }
  //          }
    //    }
    }

    public void AttackPlayer(CharacterStats playerHealth)
    {
        if (attackCooldown <= 0f)
        {

            int damage = CalculateDamage();
            playerHealth.TakeDamage(damage);

            Debug.Log("Taking damage");

            attackCooldown = 1f / attackSpeed;
            lastAttackTime = Time.time;

            if(gameObject.name == "Big boss weak")
            {
                animator.SetTrigger("Attack");
                
                for(int i = 0; i < effect.Length; i++)
                {
                    effect[i].Play();
                }
            }
        }
    }

    private int CalculateDamage()
    {
        // 可以在这里添加随机变化或基于难度的伤害计算
        return baseDamage;
    }
}