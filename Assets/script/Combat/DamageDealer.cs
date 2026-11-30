using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageDealer : MonoBehaviour
{
    public static DamageDealer instance;

    void Awake()
    {
        instance = this;
    }

    public bool canDealDamage = false;
    public bool isClickedMouse0 = false; //not sure got use or not
    public float weaponLength;
    public float weaponDamage; //may be not use

    public bool isClickedMouse0_ = false;

    public LayerMask layerMask;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            //isClickedMouse0 = true;
            StartCoroutine(BasicAttack_ClickedMouse0());
        }

        if(isClickedMouse0_)
        {
            RaycastHit hit;

            //int layerMask = 1 << 9;

            if (Physics.Raycast(transform.position, -transform.up, out hit, weaponLength, layerMask))
            {
                canDealDamage = true;
                Debug.Log("new version attacking enemy isClickedMouse0_ = "+gameObject.name);
                //isClickedMouse0 = false; //canDealDamage.Activate();
            }
        }

        for(int i = 0; i < PlayerCombat.instance.skillOnCD.Length; i++)
        {
            if (PlayerCombat.instance.skillOnCD[i] == true)
            {
                isClickedMouse0_ = true;
            }
        }

        for (int i = 0; i < PlayerCombat.instance.ultiOnCD.Length; i++)
        {
            if (PlayerCombat.instance.ultiOnCD[i] == true)
            {
                isClickedMouse0_ = true;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position - transform.up * weaponLength);
    }

    IEnumerator BasicAttack_ClickedMouse0()
    {
        isClickedMouse0_ = true;
        Debug.Log("basic attack 1 start");

        yield return new WaitForSeconds(1);

        isClickedMouse0_ = false;
        Debug.Log("basic attack 1 stop");
    }
}
