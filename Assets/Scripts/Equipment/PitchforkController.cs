using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Hanldes pitchfork interactions and notifies
// interested systems when the player pokes an object.
public class PitchforkController : MonoBehaviour
{
    [SerializeField] private float pokeDistance = 3f;

    private EquipmentController equipmentController;

    public event Action PokePerformed;
    public event Action<Collider> PokeHit;

    void Awake()
    {
        equipmentController = GetComponent<EquipmentController>();
    }

    void Update()
    {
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
    /// and notifies interested systems when a poke is performed
    /// or an object is hit.
    /// </summary>
    private void TryPoke()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            return;
        }

        // Notify presentation systems even if the poke misses.
        PokePerformed?.Invoke();

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, pokeDistance))
        {
            PokeHit?.Invoke(hit.collider);
        }
    }
}
