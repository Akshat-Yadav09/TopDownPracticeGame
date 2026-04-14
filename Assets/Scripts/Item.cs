using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Item : MonoBehaviour
{
    public int ID;
    public string itemName;
    public virtual void PickUp()
    {
        Sprite itemIcon = GetComponent<SpriteRenderer>().sprite;
        if(ItemPickUpUIController.Instance != null)
        {
            ItemPickUpUIController.Instance.ShowItemPickup(itemName, itemIcon);
        }
        else
        {
            Debug.LogWarning("ItemPickUpUIController instance not found. Cannot show item pickup UI.");
        }
    }
}
