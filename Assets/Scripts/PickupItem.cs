using UnityEngine;

public class PickupItem : Item
{
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            // broadcast pickup event
            InventoryEventManager.ItemPickedUp(this);

            Destroy(gameObject);
        }
    }
}
