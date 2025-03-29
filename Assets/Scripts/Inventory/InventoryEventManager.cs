using UnityEngine;

public class InventoryEventManager : MonoBehaviour
{
    public delegate void ItemPickupHandler(Item item);
    public static event ItemPickupHandler OnItemPickup;

    public static void ItemPickedUp(Item item)
    {
        if (OnItemPickup != null)
        {
            OnItemPickup(item);
        }
    }
}
