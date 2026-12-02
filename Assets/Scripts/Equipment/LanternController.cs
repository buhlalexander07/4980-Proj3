using UnityEngine;

// Controls the player's light based on their equipped item.
public class LanternController : MonoBehaviour
{
    private EquipmentController equipmentController;
    private Light playerLight;

    void Awake()
    {
        // Find the equipment controller and existing player light.
        equipmentController = GetComponent<EquipmentController>();
        playerLight = GetComponent<Light>();
    }

    void OnEnable()
    {
        // Listen for equipment changes and set the initial light state.
        equipmentController.EquipmentChanged += UpdateLight;
        UpdateLight(equipmentController.EquippedItem);
    }

    void OnDisable()
    {
        // Stop listening when this component is disabled.
        equipmentController.EquipmentChanged -= UpdateLight;
    }

    private void UpdateLight(EquipmentType item)
    {
        // Only illuminate the surroundings while the Lanter is equipped.
        playerLight.enabled = item == EquipmentType.Lantern;
    }
}
