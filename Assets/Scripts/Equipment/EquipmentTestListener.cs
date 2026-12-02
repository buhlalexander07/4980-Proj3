using UnityEngine;

// Tests equipment changes and their notifications.
public class EquipmentTestListener : MonoBehaviour
{
    [SerializeField] private EquipmentController equipmentController;

    private void OnEnable()
    {
        equipmentController.EquipmentChanged += OnEquipmentChanged;
    }

    private void Start()
    {
        InventoryController inventory = equipmentController.GetComponent<InventoryController>();

        // Acquire two items for testing.
        inventory.AcquireItem(EquipmentType.Lead);
        inventory.AcquireItem(EquipmentType.Lantern);

        // Test forward switching from no equipment.
        equipmentController.SetEquippedItem(EquipmentType.None);
        equipmentController.SwitchToNextItem();
        Debug.Log("Forward from None: " + equipmentController.EquippedItem);

        // Switch to the next owned item.
        equipmentController.SwitchToNextItem();
        Debug.Log("Next item: " + equipmentController.EquippedItem);

        // Test reverse switching.
        equipmentController.SwitchToPreviousItem();
        Debug.Log("Previous item: " + equipmentController.EquippedItem);
    }

    private void OnDisable()
    {
        equipmentController.EquipmentChanged -= OnEquipmentChanged;
    }

    private void OnEquipmentChanged(EquipmentType item)
    {
        Debug.Log("Equipment changed to: " + item);
    }
}
