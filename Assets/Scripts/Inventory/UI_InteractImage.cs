using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_InteractImage : MonoBehaviour
{
   public InventoryManager inventoryManager;

    [Header("UI Elements")]
    [SerializeField] private RawImage[] interactImages;
    [SerializeField] private string[] itemNames;

    void Update()
    {
       for (int i = 0; i< interactImages.Length; i++)
       {
           UpdateInventoryImage(interactImages[i], itemNames[i]);
        }
    }

    private void UpdateInventoryImage(RawImage image, string itemName)
    {
        bool hasItem = inventoryManager.HasItem(itemName);
        image.enabled = hasItem;
    }
}
