using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class InventoryItem
{
    public string itemName;
    public int quantity;
}

public class InventoryManager : MonoBehaviour
{ 
    public HashSet<InventoryItem> inventory = new HashSet<InventoryItem>();
    public void AddItem(string itemName, int quantity = 1)
    {
        InventoryItem existingitem = inventory.FirstOrDefault(i => i.itemName == itemName);
        if (existingitem != null)
        {
            existingitem.quantity++;
        }
    }
    public bool HasItem(string itemName)
    {
       InventoryItem existingitem = inventory.FirstOrDefault(i => i.itemName == itemName);
       return existingitem != null && existingitem.quantity > 0;
    }
}
