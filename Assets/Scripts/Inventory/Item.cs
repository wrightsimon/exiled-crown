using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] int id;
    [SerializeField] string itemName;
    [SerializeField] string description;

    public int GetItemID()
    {
        return id;
    }
    
    public string GetItemName()
    {
        return itemName;
    }
}
