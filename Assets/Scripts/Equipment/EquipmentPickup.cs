using UnityEngine;

// Represents an equipment item that can be collected from the world.
public class EquipmentPickup : MonoBehaviour
{
    [SerializeField] private EquipmentType itemType;

    // Adds this item to the player's inventory and removes it from the world.
    public void PickUp(InventoryController inventory)
    {
        // Do not collect an invalid item or an item already owned.
        if (itemType == EquipmentType.None || inventory.HasItem(itemType))
        {
            return;
        }

        // Give the item to the player.
        inventory.AcquireItem(itemType);

        // Remove the collected object from the scene.
        Destroy(gameObject);
    }
}
