using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimatorController : MonoBehaviour
{
    NavMeshAgent agent;
    public Animator animator;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // 获取 NavMeshAgent 的速度
        Vector3 velocity = agent.velocity;

        // 计算水平速度（忽略垂直方向）
        float horizontalSpeed = new Vector3(velocity.x, 0, velocity.z).magnitude;

        // 将速度传递给 Animator
        animator.SetFloat("Speed", horizontalSpeed);
    }
}
