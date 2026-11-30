using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    #region Singleton
    public static ItemManager Instance;

    void Awake()
    {
        Instance = this;
    }
    #endregion

    public GameObject currentWeapon;
    public GameObject[] weaponList; //0 = ganyu, 1 = wood sword, 2 = villager girl, 3 = tree

    public PlayerCombat playerCombat;

    [Header("CarBoot")]
    public GameObject[] weaponList2; //0 = ganyu, 1 = wood sword, 2 = villager girl, 3 = tree

    //public LayerMask boxLayer;

    // Start is called before the first frame update
    [Header("CarBoot")]
    public bool isCrowBar = false;

    void Start()
    {
        //currentWeapon.SetActive(false);
        for(int i = 0; i < weaponList.Length; i++)
        {
            weaponList[i].SetActive(false);
        }

        for (int i = 0; i < weaponList2.Length; i++)
        {
            weaponList2[i].SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

 /*   public void UseSpring()
    {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, Vector3.down, out hit, 0.1f, boxLayer))
            {
                Vector3 localPlayerPosition = transform.position;
                localPlayerPosition.y = 3;
                //localPlayerPosition.x = (float)-7;
                GameObject copyObject = Instantiate(spring, localPlayerPosition, Quaternion.identity);
                //Vector3 newPosition = localPlayerPosition + Vector3.forward * 12.6f + Vector3.left * 7f + Vector3.down * 3f;
                copyObject.transform.position = localPlayerPosition;
                Debug.Log("Down is box");
            }
            else
            {
                Vector3 localPlayerPosition = transform.position;
                localPlayerPosition.y = 1;
                //localPlayerPosition.x = (float)-7;
                GameObject copyObject = Instantiate(spring, localPlayerPosition, Quaternion.identity);
                //Vector3 newPosition = localPlayerPosition + Vector3.forward * 12.6f + Vector3.left * 7f + Vector3.down * 3f;
                copyObject.transform.position = localPlayerPosition;
                Debug.Log("Down is ground");
            }
        
    }*/

    public void Ganyu()
    {
        for (int i = 0; i < weaponList.Length; i++)
        {
            weaponList[i].SetActive(false);
            weaponList[0].SetActive(true);
        }

        playerCombat.baseDamage = 10;
        playerCombat.baseDamage += 20;
    }

    public void WoodSword()
    {
        //currentWeapon.SetActive(true);
        //currentWeapon = weaponList[1];

        for (int i = 0; i < weaponList.Length; i++)
        {
            weaponList[i].SetActive(false);
            weaponList[1].SetActive(true);
        }

        playerCombat.baseDamage = 10;
        playerCombat.baseDamage += 10;
    }

    public void VillagerGirl()
    {
        for (int i = 0; i < weaponList.Length; i++)
        {
            weaponList[i].SetActive(false);
            weaponList[2].SetActive(true);
        }

        playerCombat.baseDamage = 10;
        playerCombat.baseDamage += 20;
    }

    public void TreeWeapon()
    {
        for (int i = 0; i < weaponList.Length; i++)
        {
            weaponList[i].SetActive(false);
            weaponList[3].SetActive(true);
        }

        playerCombat.baseDamage = 10;
        playerCombat.baseDamage += 30;
    }

    public void FlashLight()
    {
        for(int i = 0;i < weaponList2.Length;i++)
        {
            weaponList2[i].SetActive(false);
            weaponList2[0].SetActive(true);
        }
    }

    public void Crowbar()
    {
        isCrowBar = true;
    }

    public void FalseAll()
    {
        for(int i = 0;i < weaponList2.Length; i++)
        {
            weaponList2[i].SetActive(false);
        }

        //isCrowBar = false;
    }



    void PrintAllChildren(Transform parent)
    {
        foreach (Transform child in parent)
        {
            Debug.Log(child.name);
            PrintAllChildren(child);
        }
    }
}
