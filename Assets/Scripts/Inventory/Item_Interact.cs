using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Item_Interact : MonoBehaviour, Inv_Interactable
{
    public InventoryManager inventoryManager;

    public void Inv_Interact()
    {
        Debug.Log("Interacted with item: " + gameObject.name);
        inventoryManager.AddItem(gameObject.name);
        Destroy(gameObject, 0.1f);
    }
}
