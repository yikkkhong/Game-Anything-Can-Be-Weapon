using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 单个背包格子，只负责显示和选中颜色。
/// </summary>
public class InventorySlot : MonoBehaviour
{
    public Image icon;
    public Item item;

    public Color selectedColor = Color.green;
    public Color defaultColor = Color.white;

    public void AddItem(Item newItem)
    {
        item = newItem;

        if (icon != null)
        {
            icon.sprite = item != null ? item.icon : null;
            icon.enabled = icon.sprite != null;
        }
    }

    public void ClearSlot()
    {
        item = null;

        if (icon != null)
        {
            icon.sprite = null;
            icon.enabled = false;
        }
    }

    public void UseItem()
    {
        if (item != null)
        {
            item.Use();
        }
    }

    public void SetSelected(bool isSelected)
    {
        if (icon != null)
        {
            icon.color = isSelected ? selectedColor : defaultColor;
        }
    }
}
