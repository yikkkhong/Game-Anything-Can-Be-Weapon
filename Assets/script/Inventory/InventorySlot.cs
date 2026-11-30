using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image icon;
    public Item item;

    public Color selectedColor = Color.green;
    public Color defaultColor = Color.white;

    //public GameObject itemPrefab;

    public void AddItem(Item newItem)
    {
        item = newItem;

        icon.sprite = item.icon;
        icon.enabled = true;

        //itemPrefab = item.itemPrefab2;

        //slider.SetActive(true);
    }

    public void ClearSlot()
    {
        item = null;
        icon.sprite = null;
        icon.enabled = false;

        //slider.SetActive(false);
    }

    public void OnRemoveButton()
    {
        Inventory.instance.Remove(item);

    }

    public void UseItem()
    {
        if (item != null)
        {
            item.Use();
        }

        else
        {
            return;
        }
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetSelected(bool isSelected)
    {
        if (icon != null)
        {
            icon.color = isSelected ? selectedColor : defaultColor;
        }
    }
}
