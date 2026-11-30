using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    NavMeshAgent agent;

    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if(agent != null)
        {
            if (agent.remainingDistance < agent.stoppingDistance)
            {
                Vector3 randomSpot = Random.insideUnitSphere * 10f;
                NavMeshHit navMeshHit;
                NavMesh.SamplePosition(transform.position + randomSpot, out navMeshHit, 10f, NavMesh.AllAreas);
                agent.SetDestination(navMeshHit.position);
            }
        }
    }
}
