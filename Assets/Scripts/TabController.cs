using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class TabController : MonoBehaviour
{
        public UnityEngine.UI.Image[] tabImage;
        public GameObject[] Pages;
    // Start is called before the first frame update
    void Start()
    {
        ActivateTab(0);
    }

    public void ActivateTab(int tabno)
    {
        for (int i = 0; i < Pages.Length; i++)
        {
            
            Pages[i].SetActive(false);
            tabImage[i].color=Color.grey;
        }
        Pages[tabno].SetActive(true);
        tabImage[tabno].color=Color.white;
    }
}
