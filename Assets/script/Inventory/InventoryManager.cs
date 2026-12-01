using UnityEngine;

/// <summary>
/// 数字键 1-9 选择背包格子，并把选中的 Item 交给 PlayerWeaponController。
/// 不再用 string 名字判断武器。
/// </summary>
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public Transform itemsParent;
    public PlayerWeaponController weaponController;

    public int selectedIndex = 0;

    private InventorySlot[] slots;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        slots = itemsParent != null ? itemsParent.GetComponentsInChildren<InventorySlot>(true) : new InventorySlot[0];

        if (weaponController == null)
        {
            weaponController = FindAnyObjectByType<PlayerWeaponController>();
        }

        if (Inventory.instance != null)
        {
            Inventory.instance.onItemChangedCallBack += Refresh;
        }

        Refresh();
    }

    private void OnDestroy()
    {
        if (Inventory.instance != null)
        {
            Inventory.instance.onItemChangedCallBack -= Refresh;
        }
    }

    private void Update()
    {
        for (int i = 0; i < slots.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectSlot(i);
                break;
            }
        }
    }

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= slots.Length)
        {
            return;
        }

        if (selectedIndex >= 0 && selectedIndex < slots.Length)
        {
            slots[selectedIndex].SetSelected(false);
        }

        selectedIndex = index;
        slots[selectedIndex].SetSelected(true);
        EquipSelected();
    }

    private void Refresh()
    {
        if (slots == null || slots.Length == 0)
        {
            return;
        }

        selectedIndex = Mathf.Clamp(selectedIndex, 0, slots.Length - 1);
        slots[selectedIndex].SetSelected(true);
        EquipSelected();
    }

    private void EquipSelected()
    {
        if (weaponController == null)
        {
            weaponController = FindAnyObjectByType<PlayerWeaponController>();
        }

        if (weaponController == null)
        {
            return;
        }

        Item item = GetItemAt(selectedIndex);
        weaponController.Equip(item != null && item.isWeapon ? item : null);
    }

    private Item GetItemAt(int index)
    {
        if (Inventory.instance == null)
        {
            return null;
        }

        if (index < 0 || index >= Inventory.instance.items.Count)
        {
            return null;
        }

        return Inventory.instance.items[index];
    }
}
