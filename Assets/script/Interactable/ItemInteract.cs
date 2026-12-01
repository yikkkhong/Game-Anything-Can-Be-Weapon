using UnityEngine;

/// <summary>
/// 用 Item 资产作为“钥匙”的场景交互物，例如 BaseCamp / FinalDoor。
/// </summary>
public class ItemInteract : Interactable
{
    public Item item;

    public override void Interact()
    {
        if (item == null || InteractingItem.instance == null)
        {
            return;
        }

        if (item.displayName == "BaseCamp")
        {
            InteractingItem.instance.BaseCamp();
        }
        else if (item.displayName == "FinalDoor")
        {
            InteractingItem.instance.FinalDoor();
        }
    }
}
