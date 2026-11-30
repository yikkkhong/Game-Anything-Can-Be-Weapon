using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    #region Singleton

    public delegate void OnItemChanged();
    public OnItemChanged onItemChangedCallBack;

    public Dictionary<Item, int> itemDictionary = new Dictionary<Item, int>();

    public int space = 20;

    public static Inventory instance;

    void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than 1 instance of inventory found");
            return;
        }

        instance = this;
    }

    #endregion 

    public List<Item> items = new List<Item>();

    public bool Add(Item item)
    {
        if (!item.isDefaultItem)
        {
            if (items.Count >= space)
            {
                Debug.Log("Dont have enough room");
                return false;
            }
            items.Add(item);

            if (onItemChangedCallBack != null)
                onItemChangedCallBack.Invoke();
        }

        if (item != null)
        {
            if (itemDictionary.ContainsKey(item))
            {
                itemDictionary[item]++;
            }
            else
            {
                itemDictionary.Add(item, 1);
            }
        }

        return true;
    }

    public void Remove(Item item)
    {
        items.Remove(item);

        if (onItemChangedCallBack != null)
            onItemChangedCallBack.Invoke();

        if (item != null)
        {
            if (itemDictionary.ContainsKey(item))
            {
                itemDictionary[item]--;

                if (itemDictionary[item] <= 0)
                {
                    itemDictionary.Remove(item);
                }
            }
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
}
