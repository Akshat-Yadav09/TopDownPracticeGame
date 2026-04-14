using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Menu_Controller : MonoBehaviour
{
    public  GameObject menuCanvas;
    public bool  MenuOpen;
    void Start()
    {
        menuCanvas.SetActive(false);
        MenuOpen=false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            
            menuCanvas.SetActive(!menuCanvas.activeSelf);
            MenuOpen=!MenuOpen;
        }
    }
}
