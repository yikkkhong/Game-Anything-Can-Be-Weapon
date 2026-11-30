using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public float lookRadius = 100f;

    public Transform target;
    

    NavMeshAgent agent;
    EnemyCombat combat;
    // Start is called before the first frame update
    void Start()
    {
        //target = 
        agent = GetComponent<NavMeshAgent>();
        combat = GetComponent<EnemyCombat>();
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(target.position, transform.position);

        if (distance <= lookRadius)
        {
            //Vector3 targetPosition = transform.position;

            // if(target != null && Vector3.Distance(transform.position, target.position) < lookRadius)
            //{
            //  Vector3 directionToPlayer = transform.position - target.position;

            // targetPosition = transform.position + directionToPlayer.normalized * lookRadius;
            //}

            agent.SetDestination(target.position);

            if (distance <= agent.stoppingDistance)
            {
                //attack the target
                CharacterStats targetStats = target.GetComponent<CharacterStats>();
                if (targetStats != null)
                {
                    //combat.StartCoroutine(combat.AttackPlayer(targetStats));
                    combat.AttackPlayer(targetStats);
                }


                //face the target
                FaceTarget();
            }
        }

        else
        {
            if (agent != null)
            {
                Debug.Log("No player scanned");
            }
        }
    }

    public void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }
}
