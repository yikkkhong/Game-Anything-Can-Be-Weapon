using UnityEngine;

/// <summary>
/// 背包 UI：监听 Inventory 的变化，刷新所有格子。
/// </summary>
public class InventoryUI : MonoBehaviour
{
    public static InventoryUI instance;

    public Transform itemsParent;

    private Inventory inventory;
    private InventorySlot[] slots;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        inventory = Inventory.instance;

        if (inventory != null)
        {
            inventory.onItemChangedCallBack += UpdateUI;
        }

        slots = itemsParent != null ? itemsParent.GetComponentsInChildren<InventorySlot>(true) : new InventorySlot[0];
        UpdateUI();
    }

    private void OnDestroy()
    {
        if (inventory != null)
        {
            inventory.onItemChangedCallBack -= UpdateUI;
        }
    }

    public void UpdateUI()
    {
        if (inventory == null || slots == null)
        {
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (i < inventory.items.Count && inventory.items[i] != null)
            {
                slots[i].AddItem(inventory.items[i]);
            }
            else
            {
                slots[i].ClearSlot();
            }
        }
    }
}
