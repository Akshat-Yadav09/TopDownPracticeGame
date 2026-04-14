using System.Collections;
using System.Collections.Generic;
using System.IO;
using Cinemachine;
using UnityEngine;


public class SaveController : MonoBehaviour

{
    private string SaveLocation;
    private InventoryController inventoryController;
        void Start()
    {
        SaveLocation=Path.Combine(Application.persistentDataPath,"SaveData.json");
        inventoryController =FindObjectOfType<InventoryController>();
        
        LoadGame();
    }

    public void SaveGame()
    {
        SaveData saveData=new SaveData
        {
            playerpos=GameObject.FindGameObjectWithTag("Player").transform.position,
            mapboudary=FindObjectOfType<CinemachineConfiner2D>().m_BoundingShape2D.gameObject.name,
            inventorySaveData=inventoryController.GetInventoryItems()
        };
        File.WriteAllText(SaveLocation,JsonUtility.ToJson(saveData));
    }

    public void LoadGame()
    {
        if (File.Exists(SaveLocation))
        {
            SaveData saveData=JsonUtility.FromJson<SaveData>(File.ReadAllText(SaveLocation));
            GameObject.FindGameObjectWithTag("Player").transform.position=saveData.playerpos;

            FindObjectOfType<CinemachineConfiner2D>().m_BoundingShape2D=GameObject.Find(saveData.mapboudary).GetComponent<PolygonCollider2D>();
            inventoryController.SetInvetoryItem(saveData.inventorySaveData);
        }
        else
        {
            SaveGame();
        }
    }
}

