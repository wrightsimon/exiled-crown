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
    }

    void OnDisable()
    {
        InventoryEventManager.OnItemPickup -= PickupItem;
    }

    void PickupItem(Item item)
    {
        if (item.GetItemID() == 0) { _genericCurrency+=1; }
        else if (item.GetItemID() == 1) { _elfCurrency+=1; }
        else if (item.GetItemID() == 2) { _goblinCurrency+=1; }
        else if (item.GetItemID() == 3) { _humanCurrency+=1; }
        else if (item.GetItemID() == 4) { _undeadCurrency+=1; }
    }

    public int GetGenericCurrency() { return _genericCurrency; }
    public int GetElfCurrency() { return _elfCurrency; }
    public int GetGoblinCurrency() { return _goblinCurrency; }
    public int GetHumanCurrency() { return _humanCurrency; }
    public int GetUndeadCurrency() { return _undeadCurrency; }
}
