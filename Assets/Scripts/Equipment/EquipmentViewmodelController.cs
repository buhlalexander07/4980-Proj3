using UnityEngine;

// Controls which first-person equipmenmt model is visible
// based on the player's currently equipped item.
public class EquipmentViewmodelController : MonoBehaviour
{
    [SerializeField] private GameObject leadViewmodel;
    [SerializeField] private GameObject lanternViewmodel;
    [SerializeField] private GameObject pitchforkViewmodel;
    [SerializeField] private GameObject gunViewmodel;

    private EquipmentController equipmentController;

    void Awake()
    {
        equipmentController = GetComponent<EquipmentController>();
    }

    void OnEnable()
    {
        // Listen for equipment changes and synchronize initial visibility.
        equipmentController.EquipmentChanged += UpdateViewmodel;
        UpdateViewmodel(equipmentController.EquippedItem);
    }

    void OnDisable()
    {
        // Stop listening when this component is disabled.
        equipmentController.EquipmentChanged -= UpdateViewmodel;
    }

    /// <summary>
    /// Displays the viewmodel corresponding to the equipped item
    /// and hides all other equipment viewmodels.
    /// </summary>
    /// <param name="item"> The currently equippied item. </param>
    private void UpdateViewmodel(EquipmentType item)
    {
        leadViewmodel.SetActive(item == EquipmentType.Lead);
        lanternViewmodel.SetActive(item == EquipmentType.Lantern);
        pitchforkViewmodel.SetActive(item == EquipmentType.Pitchfork);
        gunViewmodel.SetActive(item == EquipmentType.Gun);
    }
}
