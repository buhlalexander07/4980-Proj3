using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Handles gunfire, ammunition, cooldown,
// and notifications to interested systems.
public class GunController : MonoBehaviour
{
    [Header("Gun Balance")]
    [SerializeField, Min(0)] private int maxAmmo = 5;
    [SerializeField, Min(0f)] private float cooldownDuration = 15f;

    private EquipmentController equipmentController;
    private float nextFireTime;

    public int CurrentAmmo { get; private set; }
    public int MaxAmmo => maxAmmo;
    public float CooldownRemaining => Mathf.Max(0f, nextFireTime - Time.time);

    public event Action<Vector3> GunFired;

    void Awake()
    {
        equipmentController = GetComponent<EquipmentController>();

        // Start each day with full ammunition.
        CurrentAmmo = maxAmmo;
    }

    void Update()
    {
        // Prevent firing while gameplay is paused.
        if (Time.timeScale == 0f)
        {
            return;
        }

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
    /// Fires the gun if ammunition is available and the cooldown
    /// has finished, then notifies interested systems.
    /// </summary>
    private void FireGun()
    {
        // Reject shots when empty or still on cooldown.
        if (CurrentAmmo <= 0 || Time.time < nextFireTime)
        {
            return;
        }

        // Consume ammunition and determine when firing is allowed again.
        CurrentAmmo--;
        nextFireTime = Time.time + cooldownDuration;

        // Notify interested systems of the successful gunshot.
        GunFired?.Invoke(transform.position);
    }
}
