using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(CharacterStats))]
public class Enemy : Interactabke
{
    public GameObject player;
    CharacterStats myStats;
    NavMeshAgent agent;

    public float currentSpeed;

    public bool canDealDamage2 = false;

    // Start is called before the first frame update
    void Start()
    {
        myStats = GetComponent<CharacterStats>();
        agent = GetComponent<NavMeshAgent>();
        //PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();

        currentSpeed = agent.speed;
    }

    void LateUpdate()
    {
        PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();

        if (Snow.instance.isSnow == true)
        {
            if (playerCombat != null)
            {
                playerCombat.AttackSnow(myStats);
            }
        }

        if (IceCube.instance.isIceCube == true)
        {

            agent.speed = 0;
        }
        else
            agent.speed = currentSpeed;

        if(DamageDealer.instance.canDealDamage == true)
        {
            Debug.Log("Using new attack");
            DamageDealer.instance.canDealDamage = false;
            if (playerCombat != null)
            {
                playerCombat.Attack(myStats);
                //Debug.Log("Attacking enemy");
            }
        }
    }

    public override void Interact()
    {
        base.Interact();

/*        PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();

        if(Input.GetMouseButtonDown(0))
        {
            if (playerCombat != null)
            {
                playerCombat.Attack(myStats);
                //Debug.Log("Attacking enemy");
            }
        }*/



        //TakeDamageFromPlayer();

        //Debug.Log("No interacting with enemy");
    }

    void TakeDamageFromPlayer()
    {
        Debug.Log("No taken dmage");
        myStats = GetComponent<CharacterStats>();
            PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();

        if (playerCombat != null)
        {
            playerCombat.Attack(myStats);
            Debug.Log("Attacking");
        }
        else
            Debug.Log("player combat is null");
    }
}
