using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    void Awake()
    {
        Instance = this;
    }
    InventorySlot[] slots;
    public int selectedIndex = 0;

    public Transform itemsParent;

    public Transform playerHand;

    public GameObject currentItem; //no use
    //public GameObject[] itemList; //0 = ganyu, 1 = wood sword

    public Image skill1;
    public Image skill2;
    public Image skill1CD;

    public Sprite noSkill1;
    public Sprite noSkill2;

    public bool[] currentHoldingWeapon;

    [Header("image ganyu")]
    public Sprite ganyuskill1;
    public Sprite ganyuskill2;

    [Header("image wood sword")]
    public Sprite woodswSkil1;
    public Sprite woodswSkil2;

    [Header("image tree")]
    public Sprite treeSkil1;
    public Sprite treeSkil2;

/*    [Header("CarBoot")]
    public bool isCarboot2 =false;*/

    // Start is called before the first frame update
    void Start()
    {
        slots = itemsParent.GetComponentsInChildren<InventorySlot>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();

        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            slots[selectedIndex].UseItem();
        }
    }

    public void HandleInput()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectSlot(i);

                if (slots[i].item != null)
                {
                    //----still error----
                    if (slots[i].item.name == "Ganyu")
                    {
                        ItemManager.Instance.Ganyu();
                        skill1.sprite = ganyuskill1;
                        skill2.sprite = ganyuskill2;

                        SetBoolOfCurrentWeapon(0);
                    }
                    else if (slots[i].item.name == "Wood Sword")
                    {
                        ItemManager.Instance.WoodSword();
                        skill1.sprite = woodswSkil1;
                        skill2.sprite = woodswSkil2;

                        SetBoolOfCurrentWeapon(1);
                    }
                    else if (slots[i].item.name == "Villager Girl")
                    {
                        ItemManager.Instance.VillagerGirl();
                    }
                    else if (slots[i].item.name == "Tree")
                    {
                        ItemManager.Instance.TreeWeapon();
                        skill1.sprite = treeSkil1;
                        skill2.sprite = treeSkil2;
                    }
                    //----carboot----
                    else if (slots[i].item.name == "flashlight")
                    {
                        ItemManager.Instance.FalseAll();
                        ItemManager.Instance.isCrowBar = false ;
                        ItemManager.Instance.FlashLight();
                    }
                    else if (slots[i].item.name == "crowbar")
                    {
                        ItemManager.Instance.FalseAll();
                        ItemManager.Instance.Crowbar();// = true;
                    }
                    else
                    {
                        ItemManager.Instance.FalseAll();
                        ItemManager.Instance.isCrowBar = false;
                        //Debug.Log("This don't have item");
                        //    skill1.sprite = noSkill1; //cause in carboot
                        //    skill2.sprite = noSkill1;
                    }
                }
                else
                {
                    ItemManager.Instance.FalseAll();
                    ItemManager.Instance.isCrowBar = false;
                    //return;
                }
                break;
            }


            //if (Input.GetKeyDown(KeyToPress.instance.useItem))
          //  {
              //  slots[i].UseItem();
            //}
        }
    }

    public void SelectSlot(int index)
    {
        if (selectedIndex >= 0 && selectedIndex < slots.Length)
        {
            slots[selectedIndex].SetSelected(false);
        }

        selectedIndex = index;

        if (selectedIndex >= 0 && selectedIndex < slots.Length)
        {
            slots[selectedIndex].SetSelected(true);
            //EquipItem(slots[selectedIndex].itemPrefab);
        }
            
 /*       if(selectedIndex >=  0 && selectedIndex < slots.Length)
        {

            if (slots[selectedIndex].item.name == "Ganyu")
            {
                ItemManager.Instance.Ganyu();
            }
            else if (slots[selectedIndex].item.name == "Wood Sword")
            {
                ItemManager.Instance.WoodSword();
            }
            //else
            //  return;
        }*/
    }

    public void EquipItem(GameObject itemPrefab) // no use
    {
        Debug.Log("test will this run");

        if (currentItem != null)
        {
            //currentItem.SetActive(false);
        }

        if (itemPrefab != null)
        {
            currentItem = Instantiate(itemPrefab, playerHand);
            currentItem.transform.localPosition = Vector3.zero;
            currentItem.transform.localRotation = Quaternion.identity;
        }
    }

    public void UseGun()
    {

    }

    public void SetBoolOfCurrentWeapon(int number)
    {
        for(int i  = 0; i < currentHoldingWeapon.Length; i++)
        {
            currentHoldingWeapon[i] = false;
            currentHoldingWeapon[number] = true;
        }
    }
}


/*
using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviourPunCallbacks
{
    InventorySlot[] slots;
    public int selectedIndex = 0;

    public Transform itemsParent;
    public Transform playerHand;

    public GameObject currentItem;
    public GameObject pickupPrompt; // UI element for pickup prompt

    private void Start()
    {
        slots = itemsParent.GetComponentsInChildren<InventorySlot>();
        // Initialize pickup prompt visibility
        if (pickupPrompt != null)
        {
            pickupPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        HandleInput();

        if (Input.GetKeyDown(KeyCode.F))
        {
            // Add logic for using items (e.g., pick up)
        }
    }

    public void HandleInput()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectSlot(i);

                if (Input.GetMouseButtonDown(0))
                {
                    slots[i].UseItem();
                }

                break;
            }
        }
    }

    public void SelectSlot(int index)
    {
        if (selectedIndex >= 0 && selectedIndex < slots.Length)
        {
            slots[selectedIndex].SetSelected(false);
        }

        selectedIndex = index;

        if (selectedIndex >= 0 && selectedIndex < slots.Length)
        {
            slots[selectedIndex].SetSelected(true);
            //EquipItem(slots[selectedIndex].itemPrefab);
        }
    }

    public void EquipItem(GameObject itemPrefab)
    {
        if (currentItem != null)
        {
            //currentItem.SetActive(false);
            Destroy(currentItem);
        }

        if (itemPrefab != null)
        {
            currentItem = Instantiate(itemPrefab, playerHand);
            currentItem.transform.localPosition = Vector3.zero;
            currentItem.transform.localRotation = Quaternion.identity;
        }
    }

    public void ShowPickupPrompt(bool show)
    {
        if (pickupPrompt != null)
        {
            pickupPrompt.SetActive(show);
        }
    }

    [PunRPC]
    public void RPC_ShowPickupPrompt(bool show)
    {
        ShowPickupPrompt(show);
    }

    // Call this method when you want to show the prompt
    public void TriggerShowPickupPrompt(bool show)
    {
        photonView.RPC("RPC_ShowPickupPrompt", RpcTarget.All, show);
    }
}
*/