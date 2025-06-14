using UnityEngine;

public class UpgradePanelController : MonoBehaviour
{
    [SerializeField] UpgradePanel upgradePanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DisablePanel();
    }

    public void EnablePanel()
    {
        upgradePanel.gameObject.SetActive(true);
        upgradePanel.GetComponent<UpgradePanel>().EnablePanel();
    }

    void DisablePanel()
    {
        upgradePanel.gameObject.SetActive(false);
    }

    public UpgradePanel GetUpgradePanel()
    {
        return upgradePanel;
    }
}
