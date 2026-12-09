using UnityEngine;

// Controls the player's light based on their equipped item.
public class LanternController : MonoBehaviour
{
    private EquipmentController equipmentController;

    [SerializeField]
    private Light lanternLight;

    void Awake()
    {
        // Find the equipment controller and existing player light.
        equipmentController = GetComponent<EquipmentController>();
    }

    private void Start()
    {
        if (GameManager.instance.hasLampBrightUpgrade)
        {
            lanternLight.intensity *= 1.5f;
        }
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
        lanternLight.enabled = item == EquipmentType.Lantern;
    }
}
