using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 敌人追击和近战。
/// 冻结状态由 EnemyStatus 提供，这里只负责在冻结时停止行动。
/// </summary>
public class EnemyController : MonoBehaviour
{
    public float lookRadius = 100f;
    public Transform target;

    private NavMeshAgent agent;
    private EnemyCombat combat;
    private EnemyStatus status;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        combat = GetComponent<EnemyCombat>();
        status = GetComponent<EnemyStatus>();
    }

    private void Update()
    {
        if (target == null)
        {
            return;
        }

        if (status != null && status.IsFrozen)
        {
            return;
        }

        float distance = Vector3.Distance(target.position, transform.position);

        if (distance <= lookRadius)
        {
            if (agent != null)
            {
                agent.SetDestination(target.position);
            }

            if (distance <= (agent != null ? agent.stoppingDistance : 2f))
            {
                CharacterStats targetStats = target.GetComponent<CharacterStats>();
                if (targetStats != null && combat != null)
                {
                    combat.AttackPlayer(targetStats);
                }

                FaceTarget();
            }
        }
    }

    public void FaceTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }
}
