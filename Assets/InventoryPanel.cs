using UnityEngine;
using TMPro;

public class InventoryPanel : MonoBehaviour
{
    PlayerInventoryManager _inventoryManager;
    [SerializeField] TMP_Text _genericCurrencyText;
    [SerializeField] TMP_Text _elfCurrencyText;
    [SerializeField] TMP_Text _goblinCurrencyText;
    [SerializeField] TMP_Text _humanCurrencyText;
    [SerializeField] TMP_Text _undeadCurrencyText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _inventoryManager = PlayerInventoryManager.Instance;

        UpdatePanel();
    }

    void OnEnable()
    {
        InventoryEventManager.OnItemPickup += CheckIfShouldUpdate;
    }

    void OnDisable()
    {
        InventoryEventManager.OnItemPickup -= CheckIfShouldUpdate;
    }

    void CheckIfShouldUpdate(Item item)
    {
        if (item.GetItemID() <= 4)
        {
            UpdatePanel();
        }
    }

    void UpdatePanel()
    {
        _genericCurrencyText.text = _inventoryManager.GetGenericCurrency().ToString();
        _elfCurrencyText.text = _inventoryManager.GetElfCurrency().ToString();
        _goblinCurrencyText.text = _inventoryManager.GetGoblinCurrency().ToString();
        _humanCurrencyText.text = _inventoryManager.GetHumanCurrency().ToString();
        _undeadCurrencyText.text = _inventoryManager.GetUndeadCurrency().ToString();
    }
}
