using UnityEngine;
using System.Collections.Generic;

public class UpgraderNPC : Interactable
{
    [SerializeField] List<Upgrade> upgrades = new List<Upgrade>();

    UpgradePanelController upgradePanelController;

    void Start()
    {
        upgradePanelController = FindFirstObjectByType<UpgradePanelController>();
    }

    void OnEnable()
    {
        UIEventManager.OnInteractionEnded += CheckShouldEndInteraction;
    }

    void OnDisable()
    {
        UIEventManager.OnInteractionEnded -= CheckShouldEndInteraction;
    }

    public override void OnInteract()
    {
        Debug.Log(this.name + " is requesting the upgrade panel ");
        upgradePanelController.EnablePanel();
        upgradePanelController.GetUpgradePanel().SetupPanel(upgrades);
    }

    void CheckShouldEndInteraction(Interactable interactable)
    {
        if (interactable == this)
        {
            upgradePanelController.DisablePanel();
        }
    }
}
