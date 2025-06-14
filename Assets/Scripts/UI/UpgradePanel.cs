using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UpgradePanel : MonoBehaviour
{
    [SerializeField] UpgradeButton buttonPrefab;
    [SerializeField] GameObject upgradesGrid;
    [SerializeField] TMP_Text upgradeName;
    [SerializeField] TMP_Text upgradeDescription;
    [SerializeField] TMP_Text upgradeCost;

    Animator animator;

    EventSystem eventSystem;
    Upgrade activeUpgrade;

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
    }

    public void DisablePanel()
    {
        animator.SetBool("IsActive", false);
        gameObject.SetActive(false);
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
        List<UpgradeButton> instantiatedButtons = new List<UpgradeButton>();
        foreach (Upgrade upgrade in upgrades)
        {
            // instantiate a button 
            UpgradeButton newButton = Instantiate(buttonPrefab, upgradesGrid.transform);
            newButton.SetupUpgradeButton(upgrade);
            Debug.Log("Adding " + newButton.name + " to list.");
            instantiatedButtons.Add(newButton);
        }
        Debug.Log("First button should be: " + instantiatedButtons[0].ToString());
        SetUpgradeInformation(instantiatedButtons[0].GetUpgrade());

        // TODO fix this
        // this is causing UpgraderNPC.OnInteract to be called twice
        //eventSystem.SetSelectedGameObject(instantiatedButtons[0]);

        // then delete old buttons
        foreach (GameObject go in oldbuttons)
        {
            Destroy(go);
        }
    }

    public void SetUpgradeInformation(Upgrade upgrade)
    {
        activeUpgrade = upgrade;

        upgradeName.text = activeUpgrade.upgradeName;
        upgradeDescription.text = activeUpgrade.description;
        upgradeCost.text = string.Format("Cost: {0} {1}", activeUpgrade.cost, upgrade.currencyType);
    }

    public void AttemptPurchase()
    {
        if (activeUpgrade != null)
        {
            InventoryEventManager.UpgradePurchaseAttempted(activeUpgrade);
            // check if player has enough funds
            // remove those funds
            // if upgrade is not passive
            // add stats to playerstats
            // if upgrade is passive
            // work out this logic later
        }
    }

}
