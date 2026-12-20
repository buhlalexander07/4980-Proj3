using UnityEngine;
using UnityEngine.InputSystem;

// Allows the player to collect equipment from the world.
public class EquipmentPickupController : MonoBehaviour
{
    [SerializeField] private float pickupDistance = 3f;

    private InventoryController inventory;

    void Awake()
    {
        inventory = GetComponent<InventoryController>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        // Only attempt a pickup when the player presses E.
        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
        {
            return;
        }

        Camera cam = Camera.main;
        if (cam == null)
        {
            return;
        }

        // Check which object the player is looking at.
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance))
        {
            EquipmentPickup pickup = hit.collider.GetComponentInParent<EquipmentPickup>();

            // Collect the item if the targeted object is equipment.
            if (pickup != null)
            {
                pickup.PickUp(inventory);
            }
        }
    }
}
