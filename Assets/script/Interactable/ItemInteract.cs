using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemInteract : Interactabke
{
    public Item item;

    public override void Interact()
    {
        base.Interact();

        InteractWithItem();
    }

    void InteractWithItem()
    {
        Debug.Log("Interacting with "+item.name);

        if(item != null)
        {
            if(item.name == "BaseCamp")
            {
                InteractingItem.instance.BaseCamp();
            }
            else if(item.name == "FinalDoor")
            {
                InteractingItem.instance.FinalDoor();
            }
        }
    }
}
