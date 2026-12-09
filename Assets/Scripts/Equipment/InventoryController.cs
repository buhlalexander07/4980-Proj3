using System.Collections.Generic;
using UnityEngine;

// Tracks which equipment items the player has acquired
public class InventoryController : MonoBehaviour
{
    [SerializeField] private List<EquipmentType> startingItems = new List<EquipmentType>();

    private List<EquipmentType> ownedItems = new List<EquipmentType>();

    void Start()
    {
        // Give the player any equipment assigned in the Inspector.
        foreach (EquipmentType item in startingItems)
        {
            if (item == EquipmentType.Lead || item == EquipmentType.Lantern)
            {
                AcquireItem(item);
            }
            else if (item == EquipmentType.Pitchfork && GameManager.instance.hasPitchforkUpgrade
                || item == EquipmentType.Gun && GameManager.instance.hasGunUpgrade)
            {
                AcquireItem(item);
            }
        }
    }

    // Checks whether the player already owns an item.
    public bool HasItem(EquipmentType item)
    {
        return ownedItems.Contains(item);
    }

    // Adds an item to the player's inventory.
    public void AcquireItem(EquipmentType item)
    {
        // Do not add an empty item or something already owned.
        if (item == EquipmentType.None || HasItem(item))
        {
            return;
        }

        ownedItems.Add(item);
    }

    // Provides the player's owned items for equipment switching.
    public List<EquipmentType> GetOwnedItems()
    {
        return new List<EquipmentType>(ownedItems);
    }
}
