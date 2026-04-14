using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEditor.Animations;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;
    public GameObject inventoryPanel;
    public GameObject slotprefab;
    public int slotCount;
    public GameObject[] itemPrefab;

    void Start()
    {
    itemDictionary =FindObjectOfType<ItemDictionary>();

    //     for(int i=0;i<slotCount;i++)
    //     {
    //         Slot slot=Instantiate(slotprefab,inventoryPanel.transform).GetComponent<Slot>();
    //         if (i < itemPrefab.Length)
    //         {
    //             GameObject item=Instantiate(itemPrefab[i],slot.transform);
    //             item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    //             slot.currentItem=item;
    //         }
    //     }
 }

    public bool AddItem(GameObject itemPrefab)
    {
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot != null && slot.currentItem==null)
            {
                GameObject newItem=Instantiate(itemPrefab,slotTransform);
                newItem.GetComponent<RectTransform>().anchoredPosition=Vector2.zero;
                slot.currentItem=newItem;
                return true;
            }

        }
        Debug.Log("Inventory is full/");
        return false;
    }
    public List<InventorySaveData> GetInventoryItems()
{
    List<InventorySaveData> invData = new List<InventorySaveData>();

    foreach(Transform slotTransform in inventoryPanel.transform)
    {
        Slot slot = slotTransform.GetComponent<Slot>();

        // FIX: Check if currentItem is NOT null (!=)
        if (slot.currentItem != null)
        {
            Item item = slot.currentItem.GetComponent<Item>();
            
            // Safety check to ensure the item GameObject actually has the Item script
            if (item != null) 
            {
                invData.Add(new InventorySaveData 
                { 
                    itemID = item.ID, 
                    slotIndex = slotTransform.GetSiblingIndex() 
                });
            }
        }
    }
    return invData;
}

    public void SetInvetoryItem(List<InventorySaveData> inventorySaveData)
    {
        //Clear panel t oavoid duplicates
        foreach(Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);
        }
        //create new slots

        for(int i=0; i < slotCount; i++)
        {
            Instantiate(slotprefab,inventoryPanel.transform);

        }

        //populate slots with the saved item
        foreach(InventorySaveData data in inventorySaveData)
        {
            if(data.slotIndex<slotCount)
            {
                Slot slot = inventoryPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>();
                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab,slot.transform);
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                    slot.currentItem=item;
                }

            }
        }
    }
}
