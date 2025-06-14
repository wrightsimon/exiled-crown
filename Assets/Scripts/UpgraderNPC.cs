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

    public override void OnInteract()
    {
        Debug.Log(this.name + " is requesting the upgrade panel ");
        upgradePanelController.EnablePanel();
        upgradePanelController.GetUpgradePanel().SetupPanel(upgrades);
    }
}
