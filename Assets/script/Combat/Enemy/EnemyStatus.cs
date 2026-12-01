using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 敌人的状态组件：现在支持冻结。
/// 技能只调用 EnemyStatus.Freeze()，不会再去改全局静态变量。
/// </summary>
[DisallowMultipleComponent]
public class EnemyStatus : MonoBehaviour
{
    public bool IsFrozen { get { return Time.time < frozenUntil; } }

    private NavMeshAgent agent;
    private float normalSpeed;
    private float frozenUntil;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            normalSpeed = agent.speed;
        }
    }

    private void Update()
    {
        if (agent != null)
        {
            agent.speed = IsFrozen ? 0f : normalSpeed;
        }
    }

    public void Freeze(float seconds)
    {
        if (seconds <= 0f)
        {
            return;
        }

        frozenUntil = Mathf.Max(frozenUntil, Time.time + seconds);
    }
}
