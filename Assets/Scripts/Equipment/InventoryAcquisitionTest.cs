using UnityEngine;

// Temporarily verifies that inventory acquisition works correctly.
public class InventoryAcquisitionTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InventoryController inventory = GetComponent<InventoryController>();
        EquipmentController equipment = GetComponent<EquipmentController>();

        // Test switching when the invetory is empty.
        equipment.SwitchToNextItem();
        Debug.Log("Empty inventory forward: " + equipment.EquippedItem);

        equipment.SwitchToPreviousItem();
        Debug.Log("Empty inventory backward: " + equipment.EquippedItem);

        // Acquire one item and test switching.
        inventory.AcquireItem(EquipmentType.Lead);

        equipment.SwitchToPreviousItem();
        Debug.Log("One item backward: " + equipment.EquippedItem);

        // Acquire another item and test forward switching.
        inventory.AcquireItem(EquipmentType.Lantern);

        equipment.SwitchToNextItem();
        Debug.Log("Next item: " + equipment.EquippedItem);

        equipment.SwitchToNextItem();
        Debug.Log("Forward wraparound: " + equipment.EquippedItem);

        // Test backward switching.
        equipment.SwitchToPreviousItem();
        Debug.Log("Previous item: " + equipment.EquippedItem);

        // Test backward switching when nothing is equipped.
        equipment.SetEquippedItem(EquipmentType.None);
        equipment.SwitchToPreviousItem();
        Debug.Log("Backward from None: " + equipment.EquippedItem);
    }
}
