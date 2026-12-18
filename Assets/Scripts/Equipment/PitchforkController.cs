using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Handles pitchfork interactions, cooldown,
// and notifications to interested systems.
public class PitchforkController : MonoBehaviour
{
    [Header("Pitchfork Balance")]
    [SerializeField] private float pokeDistance = 3f;
    [SerializeField, Min(0f)] private float cooldownDuration = 6f;

    private EquipmentController equipmentController;
    private float nextPokeTime;

    public float CooldownRemaining => Mathf.Max(0f, nextPokeTime - Time.time);

    public event Action PokePerformed;
    public event Action<Collider> PokeHit;

    void Awake()
    {
        equipmentController = GetComponent<EquipmentController>();
    }

    void Update()
    {
        // Prevent poking while gameplay is paused.
        if (Time.timeScale == 0f)
        {
            return;
        }

        // Only allow poking while the Pitchfork is equipped.
        if (equipmentController.EquippedItem != EquipmentType.Pitchfork)
        {
            return;
        }

        var mouse = Mouse.current;

        if (mouse == null)
        {
            return;
        }

        // Attempt a poke when the player presses the left mouse button.
        if (mouse.leftButton.wasPressedThisFrame)
        {
            TryPoke();
        }
    }

    /// <summary>
    /// Attempts to poke an object in front of the player
    /// if the cooldown has finished, and notifies interested systems
    /// when a poke is performed or an object is hit.
    /// </summary>
    private void TryPoke()
    {
        // Reject pokes while the pitchfork is on cooldown.
        if (Time.time < nextPokeTime)
        {
            return;
        }

        Camera cam = Camera.main;

        if (cam == null)
        {
            return;
        }

        // Determine when the next poke is allowed.
        nextPokeTime = Time.time + cooldownDuration;

        // Notify presentation systems even if the poke misses.
        PokePerformed?.Invoke();

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, pokeDistance))
        {
            PokeHit?.Invoke(hit.collider);
        }
    }
}
