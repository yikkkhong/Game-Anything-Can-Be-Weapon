using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{

    new public string name = "New Item";    // Name of the item
    public Sprite icon = null;              // Item icon
    public bool isDefaultItem = false;

    public int damageModifier;
    //public GameObject itemPrefab2 = null;

    // Called when the item is pressed in the inventory
    public virtual void Use()
    {
        // Use the item
        // Something may happen
        Debug.Log("using the item");
        ////RemoveFromInventory();

        if(name == "Ganyu")
        {
            //Debug.Log("Using Ganyu Hmmm???... (item.cs)");

            //ItemManager.Instance.Ganyu();
        }
    }

    public void RemoveFromInventory()
    {
        Inventory.instance.Remove(this);
    }

}
