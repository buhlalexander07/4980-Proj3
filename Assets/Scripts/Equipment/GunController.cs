using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Handles gunfire interactions and notifies
// interested systems when the player fires the gun.
public class GunController : MonoBehaviour
{
    private EquipmentController equipmentController;

    public event Action<Vector3> GunFired;

    void Awake()
    {
        equipmentController = GetComponent<EquipmentController>();
    }

    void Update()
    {
        // Only allow firing while the Gun is equipped.
        if (equipmentController.EquippedItem != EquipmentType.Gun)
        {
            return;
        }

        var mouse = Mouse.current;

        if (mouse == null)
        {
            return;
        }

        // Fire when the player presses the left mouse button.
        if (mouse.leftButton.wasPressedThisFrame)
        {
            FireGun();
        }
    }

    /// <summary>
    /// Fires the gun and notifies interested systems
    /// of the gunshot's position.
    /// </summary>
    private void FireGun()
    {
        GunFired?.Invoke(transform.position);
    }
}
