using UnityEngine;

public class PlayerInventoryManager : MonoBehaviour
{
    int _genericCurrency;
    int _elfCurrency;
    int _goblinCurrency;
    int _humanCurrency;
    int _undeadCurrency;

    public static PlayerInventoryManager Instance { get; set; }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); }
        else 
        { 
            DontDestroyOnLoad(this); 
            Instance = this;
        }
        
    }

    void OnEnable()
    {
        InventoryEventManager.OnItemPickup += PickupItem;
        InventoryEventManager.OnUpgradePurchaseAttempted += AttemptUpgradePurchase;
    }

    void OnDisable()
    {
        InventoryEventManager.OnItemPickup -= PickupItem;
        InventoryEventManager.OnUpgradePurchaseAttempted -= AttemptUpgradePurchase;
    }

    void PickupItem(Item item)
    {
        if (item.GetItemID() == 0) { _genericCurrency+=1; }
        else if (item.GetItemID() == 1) { _elfCurrency+=1; }
        else if (item.GetItemID() == 2) { _goblinCurrency+=1; }
        else if (item.GetItemID() == 3) { _humanCurrency+=1; }
        else if (item.GetItemID() == 4) { _undeadCurrency+=1; }
    }

    void AttemptUpgradePurchase(Upgrade upgrade)
    {
        switch (upgrade.currencyType)
        {
            case Upgrade.MoteType.Reverie:
                if (_elfCurrency >= upgrade.cost)
                {
                    _elfCurrency -= upgrade.cost;
                    InventoryEventManager.UpgradePurchased(upgrade);
                    Debug.Log(string.Format("Spending {0} {1}", upgrade.cost, upgrade.currencyType));
                } else { Debug.Log("You are too poor."); }
                break;
            case Upgrade.MoteType.Unrest:
                if (_undeadCurrency >= upgrade.cost)
                {
                    _undeadCurrency -= upgrade.cost;
                    InventoryEventManager.UpgradePurchased(upgrade);
                    Debug.Log(string.Format("Spending {0} {1}", upgrade.cost, upgrade.currencyType));
                } else { Debug.Log("You are too poor."); }
                break;
            case Upgrade.MoteType.Resolve:
                if (_humanCurrency >= upgrade.cost)
                {
                    _humanCurrency -= upgrade.cost;
                    InventoryEventManager.UpgradePurchased(upgrade);
                    Debug.Log(string.Format("Spending {0} {1}", upgrade.cost, upgrade.currencyType));
                } else { Debug.Log("You are too poor."); }
                break;
            case Upgrade.MoteType.Cunning:
                if (_goblinCurrency >= upgrade.cost)
                {
                    _goblinCurrency -= upgrade.cost;
                    InventoryEventManager.UpgradePurchased(upgrade);
                    Debug.Log(string.Format("Spending {0} {1}", upgrade.cost, upgrade.currencyType));
                } else { Debug.Log("You are too poor."); }
                break;
        }

    }

    public int GetGenericCurrency() { return _genericCurrency; }
    public int GetElfCurrency() { return _elfCurrency; }
    public int GetGoblinCurrency() { return _goblinCurrency; }
    public int GetHumanCurrency() { return _humanCurrency; }
    public int GetUndeadCurrency() { return _undeadCurrency; }
}
