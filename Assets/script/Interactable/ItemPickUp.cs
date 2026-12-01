using UnityEngine;

/// <summary>
/// 场景中的可拾取物。把 Item 资产拖到 item 字段即可。
/// </summary>
public class ItemPickUp : Interactable
{
    public Item item;

    public override void Interact()
    {
        if (item == null || Inventory.instance == null)
        {
            return;
        }

        if (Inventory.instance.Add(item))
        {
            Destroy(gameObject);
        }
    }
}
