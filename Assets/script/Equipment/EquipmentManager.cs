using System.Collections;
using System.Collections.Generic;
//using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentManager : MonoBehaviour
{
    #region Singleton
    public static EquipmentManager instance;

    void Awake()
    {
        instance = this;
        //if(slotIndexPublic != 0)
        //  currentEquipment[slotIndexPublic].durabilityInitialized = false;
    }

    #endregion

    public Equipment[] currentEquipment;

    public delegate void OnEquipmentChanged(Equipment newItem, Equipment oldItem);
    public OnEquipmentChanged onEquipmentChanged;

    Inventory inventory;

    public int slotIndexPublic;

    //public Status status;
    public bool isEquip = false;

    //Equipment equipment;
    void Start()
    {
        inventory = Inventory.instance;

        int numSlots = System.Enum.GetNames(typeof(EquipmentSlot)).Length;
        currentEquipment = new Equipment[numSlots];
        //equipment = Equipment.instance;
        //equipment.currentDurability = equipment.durability;
        //if(currentEquipment!=null )
        //  currentEquipment[slotIndexPublic].currentDurability = currentEquipment[slotIndexPublic].durability;
    }

    public void Equip(Equipment newItem)
    {
        int slotIndex = (int)newItem.equipSlot;
        slotIndexPublic = slotIndex;
        Equipment oldItem = null;

        if (currentEquipment[slotIndex] != null)
        {
            oldItem = currentEquipment[slotIndex];
            inventory.Add(oldItem);
        }

        if (onEquipmentChanged != null)
        {
            onEquipmentChanged.Invoke(newItem, oldItem);
        }

        currentEquipment[slotIndex] = newItem;

        isEquip = true;
        currentEquipment[slotIndex].isDeducting = true;

        if (slotIndex == 3)
        {
            //status.slot1Image.sprite = newItem.icon;
        }
        if (slotIndex == 0)
        {
            //status.slot2Image.sprite = newItem.icon;
        }

        if (currentEquipment[slotIndexPublic] != null && currentEquipment[slotIndexPublic].durabilityInitialized == false)
        {
            currentEquipment[slotIndexPublic].currentDurability = currentEquipment[slotIndexPublic].durability;
            currentEquipment[slotIndexPublic].durabilityInitialized = !currentEquipment[slotIndexPublic].durabilityInitialized;
        }
        //DeductDurability(10);
    }

    public void Unequip(int slotIndex)
    {
        if (currentEquipment[slotIndex] != null)
        {
            currentEquipment[slotIndex].isDeducting = false;

            Equipment oldItem = currentEquipment[slotIndex];
            inventory.Add(oldItem);

            currentEquipment[slotIndex] = null;

            if (onEquipmentChanged != null)
            {
                onEquipmentChanged.Invoke(null, oldItem);
            }
        }

        isEquip = false;

        if (slotIndex == 3)
        {
            //status.slot1Image.sprite = status.none;
        }
        if (slotIndex == 0)
        {
            //status.slot2Image.sprite = status.none;
        }
    }

    public void UnequipAll()
    {
        for (int i = 0; i < currentEquipment.Length; i++)
        {
            Unequip(i);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.U))
            UnequipAll();

        if (slotIndexPublic >= 0 && slotIndexPublic < currentEquipment.Length)
        {
            if (currentEquipment[slotIndexPublic] != null && currentEquipment[slotIndexPublic].currentDurability <= 0)
            {
                Debug.Log("its 0, destroy");
            }
        }

        StartCoroutine(deductDurability());
    }

    public void DeductDurability(int amount)
    {
        if (currentEquipment[slotIndexPublic] != null && currentEquipment[slotIndexPublic].isDeducting)
        {
            currentEquipment[slotIndexPublic].currentDurability -= amount;

            if (currentEquipment[slotIndexPublic].currentDurability <= 0)
            {
                Equipment weapon = currentEquipment[(int)EquipmentSlot.Weapon];
                if (weapon != null)
                {
                    weapon.currentDurability--;

                    if (weapon.currentDurability <= 0)
                    {
                        Debug.Log(weapon.name + " durability = 0");
                    }
                }
            }
        }
    }

    IEnumerator deductDurability()
    {
        while (currentEquipment[slotIndexPublic] != null && currentEquipment[slotIndexPublic].isDeducting)
        {
            currentEquipment[slotIndexPublic].currentDurability--;
            //Equipment.instance.currentDurability--;

            Debug.Log("deduct start");

            yield return new WaitForSeconds(1f);
        }
    }
}
