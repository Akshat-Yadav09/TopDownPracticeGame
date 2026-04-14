using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class ItemPickUpUIController : MonoBehaviour
{
    
    public static ItemPickUpUIController Instance {get;private set;}

    public GameObject popUpPrefab;
    public int max_PopUp=5;
    public float PopUpDuration=3f;

    private readonly Queue<GameObject> activePopUps= new();


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.Log("Multiple item pickup at same time .Destroy one");
            Destroy(gameObject);
        }
    }

    public void ShowItemPickup(String itemName, Sprite itemIcon)
    {
        GameObject newPopup= Instantiate(popUpPrefab,transform);
        newPopup.GetComponentInChildren<TMP_Text>().text = itemName;

        Image itemImage= newPopup.transform.Find("ItemIcon")?.GetComponent<Image>();
        if (itemImage != null)
        {
            itemImage.sprite = itemIcon;
        }

        activePopUps.Enqueue(newPopup);
        if (activePopUps.Count > max_PopUp)
        {
            GameObject oldPopup = activePopUps.Dequeue();
            if (oldPopup != null)
            {
                Destroy(oldPopup);
            }
        }

        //Fade out and destroy the pop-up after a certain duration
        StartCoroutine(FadeOutAndDestroy(newPopup));
    }

    

private IEnumerator FadeOutAndDestroy(GameObject popup)
{
    yield return new WaitForSeconds(PopUpDuration);

    if (popup != null)
    {
        // Try to get the component
        CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>();

        // FIX: If it doesn't exist, add it automatically!
        if (canvasGroup == null)
        {
            canvasGroup = popup.AddComponent<CanvasGroup>();
        }

        // Define a strict fade duration (e.g. 0.5 seconds)
        float fadeDuration = 0.5f; 
        float startAlpha = canvasGroup.alpha;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            if (popup == null) yield break;

            timer += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, timer / fadeDuration);
            yield return null;
        }
        
        // Actually destroy the object
        if (popup !=null) Destroy(popup);
    }
}
}
