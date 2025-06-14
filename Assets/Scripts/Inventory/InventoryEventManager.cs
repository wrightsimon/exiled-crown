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

    public delegate void UpgradePurchaseAttemptedHandler(Upgrade upgrade);
    public static event UpgradePurchaseAttemptedHandler OnUpgradePurchaseAttempted;

    public static void UpgradePurchaseAttempted(Upgrade upgrade)
    {
        if (OnUpgradePurchaseAttempted != null)
        {
            OnUpgradePurchaseAttempted(upgrade);
        }
    }

    public delegate void UpgradePurchasedHandler(Upgrade upgrade);
    public static event UpgradePurchasedHandler OnUpgradePurchased;

    public static void UpgradePurchased(Upgrade upgrade)
    {
        if (OnUpgradePurchased != null)
        {
            OnUpgradePurchased(upgrade);
        }
    }
}
