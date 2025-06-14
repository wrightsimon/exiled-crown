using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UpgradePanel : MonoBehaviour
{
    [SerializeField] GameObject buttonPrefab;
    [SerializeField] GameObject upgradesGrid;
    [SerializeField] TMP_Text upgradeName;
    [SerializeField] TMP_Text upgradeDescription;

    Animator animator;

    EventSystem eventSystem;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        eventSystem = FindFirstObjectByType<EventSystem>();
    }

    public void OnUpgradeClick()
    {
        // get info from clicked button
        // set upgradeName and upgradeDescription
    }

    public void EnablePanel()
    {
        animator.SetBool("IsActive", true);
        eventSystem.SetSelectedGameObject(this.gameObject);
    }

    public void SetupPanel(List<Upgrade> upgrades)
    {
        // grab all current buttons
        List<GameObject> oldbuttons = new List<GameObject>();
        foreach (Transform child in upgradesGrid.transform)
        {
            oldbuttons.Add(child.gameObject);
        }
        // then instantiate new buttons
        List<GameObject> instantiatedButtons = new List<GameObject>();
        foreach (Upgrade upgrade in upgrades)
        {
            // instantiate a button 
            GameObject newButton = Instantiate(buttonPrefab, upgradesGrid.transform);
            newButton.GetComponent<Image>().sprite = upgrade.icon;
            newButton.name = upgrade.name;
            Debug.Log("Adding " + newButton.name + " to list.");
            instantiatedButtons.Add(newButton.gameObject);
        }
        Debug.Log("First button should be: " + instantiatedButtons[0].ToString());

        // TODO fix this
        // this is causing UpgraderNPC.OnInteract to be called twice
        //eventSystem.SetSelectedGameObject = instantiatedButtons[0];

        // then delete old buttons
        foreach (GameObject go in oldbuttons)
        {
            //Destroy(go);
        }
    }

}
