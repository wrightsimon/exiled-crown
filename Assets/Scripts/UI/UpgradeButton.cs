using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UpgradeButton : Button
{
    Upgrade upgrade { get; set; }


    public void SetupUpgradeButton(Upgrade upgrade)
    {
        this.upgrade = upgrade;
        this.name = upgrade.name;
        this.GetComponent<Image>().sprite = upgrade.icon;
    }

    public void OnClick()
    {
        FindFirstObjectByType<UpgradePanel>().SetUpgradeInformation(upgrade);
    }

    public Upgrade GetUpgrade()
    {
        return upgrade;
    }
}
