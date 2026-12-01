using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家的物品列表。UI、装备、拾取都只通过这里读写。
/// </summary>
public class Inventory : MonoBehaviour
{
    public static Inventory instance;

    public delegate void OnItemChanged();
    public event OnItemChanged onItemChangedCallBack;

    public List<Item> items = new List<Item>();
    public int space = 9;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.LogWarning("场景里有多个 Inventory，已忽略重复的那个。");
            return;
        }

        instance = this;
    }

    public bool Add(Item item)
    {
        if (item == null)
        {
            return false;
        }

        if (item.isDefaultItem)
        {
            return true;
        }

        if (items.Count >= space)
        {
            Debug.Log("背包已满");
            return false;
        }

        items.Add(item);
        NotifyChanged();
        return true;
    }

    public bool Remove(Item item)
    {
        if (items.Remove(item))
        {
            NotifyChanged();
            return true;
        }

        return false;
    }

    public bool Contains(Item item)
    {
        return item != null && items.Contains(item);
    }

    private void NotifyChanged()
    {
        if (onItemChangedCallBack != null)
        {
            onItemChangedCallBack.Invoke();
        }
    }
}
