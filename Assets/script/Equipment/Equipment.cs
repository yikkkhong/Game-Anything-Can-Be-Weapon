using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New Equipment", menuName = "Inventory/Equipment")]
public class Equipment : Item
{
    #region Singleton
    public static Equipment instance;

    void Awake()
    {
        instance = this;
    }

    #endregion

    public Equipment()
    {
        durabilityInitialized = false;
    }

    public EquipmentSlot equipSlot;

    [Header("Modifiers")]
    public int armorModifier;
    //public int damageModifier;
    public int speedModifier;
    public int damageTreeModifier;
    public int damageRockModifier;

    [Header("Ingredients needed")]
    public int woodNeeded;
    public int stoneNeeded;
    public int meatNeeded;
    public int spiritNeeded;

    [Header("WeaponHealth")]
    public int durability;
    public int currentDurability;
    public float storeCurrentDurability;
    public bool isDeducting = false;
    public bool durabilityInitialized;

    public override void Use()
    {
        base.Use();

        //equip the item
        //EquipmentManager.instance.Equip(this);

        //remove the item
        //RemoveFromInventory();
    }

    void Start()
    {

    }

    void Update()
    {

    }
}

public enum EquipmentSlot
{
    Head, Chest, Legs, Weapon, Shield, Feet
}
