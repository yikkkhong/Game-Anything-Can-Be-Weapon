using UnityEngine;

[CreateAssetMenu(fileName = "New Equipment", menuName = "Anything Can Be Weapon/Equipment", order = 1)]
public class Equipment : Item
{
    public EquipmentSlot equipSlot;

    [Header("Modifiers")]
    public int armorModifier;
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

    public Equipment()
    {
        durabilityInitialized = false;
    }
}

public enum EquipmentSlot
{
    Head, Chest, Legs, Weapon, Shield, Feet
}
