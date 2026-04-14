using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
   public Vector3 playerpos;
   public string mapboudary;  //It is for the map transition stuuf
   public List<InventorySaveData> inventorySaveData;


}
