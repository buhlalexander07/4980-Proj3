using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class LeadController : MonoBehaviour
{
    [SerializeField] float reachDistance = 3f;
    [SerializeField] private EquipmentController equipmentController;
    [SerializeField] private float maxLeadRange = 6f;

    private Leadable current;   // the animal we're leading right now, null if none
    private Leadable current2;
    public bool aimingAtAnimal;  // true when the crosshair is over a leadable in reach
    public bool AimingAtAnimal => aimingAtAnimal;
    public bool IsLeading => current != null || current2 != null;

    // Notify presentation systems of successful voluntary lead interactions.
    public event Action LeadAttached;
    public event Action LeadReleased;

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        var mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }

        // Crosshair check
        var cam = Camera.main;
        aimingAtAnimal = false;
        if (cam != null)
        {
            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            Debug.DrawRay(cam.transform.position, cam.transform.forward * 20);
            Leadable animal;
            if (Physics.Raycast(ray, out RaycastHit hoverHit, reachDistance))
            {
                // Show an interactable crosshair only for eligible objects.
                animal = hoverHit.collider.GetComponentInParent<Leadable>();
                aimingAtAnimal = CanInteractWith(animal);
            }
        }

        // Grab
        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (current == null || current2 == null)
            {
                TryStartLead();
            }
        }
        // Release
        if (mouse.rightButton.wasPressedThisFrame)
        {
            if (current != null || current2 != null)
            {
                TryStopLead();
            }
        }

        // Drop lead if too far away from player
        if (current != null && (transform.position - current.transform.position).magnitude >= maxLeadRange)
        {
            ForceReleaseAnimal1();
        }
        if (current2 != null && (transform.position - current2.transform.position).magnitude >= maxLeadRange)
        {
            ForceReleaseAnimal2();
        }
    }

    private bool CanInteractWith(Leadable animal)
    {
        // All animal interactions require the Lead, including disguised monsters.
        return animal != null && equipmentController != null && equipmentController.EquippedItem == EquipmentType.Lead;
    }

    /// <summary>
    /// Attempts to interact with an eligible animal in front of the player.
    /// Normal animals begin following, while monsters handle their own interaction.
    /// </summary>
    private void TryStartLead()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            return;
        }

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, reachDistance))
        {
            Leadable animal = hit.collider.GetComponentInParent<Leadable>();

            // Ignore objects that cannot be interacted with
            if (!CanInteractWith(animal))
            {
                return;
            }

            // Let the animal decide whether to follow or trigger
            // its monster interaction.
            if (!animal.IsBeingLed)
            {
                if (current == null || (GameManager.instance.hasMultiLead && current2 == null))
                {
                    animal.StartLeading(transform);

                    // Play attachment feedback only if the animal actually starts following.
                    if (animal.IsBeingLed)
                    {
                        LeadAttached?.Invoke();
                    }
                }
            }

            // Track an animal only if it actually started following.
            // Monsters trigger their attack instead of following.
            if (animal.IsBeingLed)
            {
                if(current == null)
                {
                    current = animal;
                }
                else if(GameManager.instance.hasMultiLead && current2 == null)
                {
                    current2 = animal;
                }
            }
        }
    }

    private void TryStopLead()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            return;
        }

        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, reachDistance))
        {
            Leadable animal = hit.collider.GetComponentInParent<Leadable>();

            // Ignore objects that cannot be interacted with
            if (!CanInteractWith(animal))
            {
                return;
            }

            // Let the animal decide whether to follow or trigger
            // its monster interaction.
            if (animal.IsBeingLed)
            {
                animal.StopLeading();
                if(current == animal)
                {
                    current = null;
                }
                if(current2 == animal)
                {
                    current2 = null;
                }

                // Notify listeners of a successful voluntary release.
                LeadReleased?.Invoke();
            }
        }
    }

    // Force-releases the animal being led (used when the monster knocks the
    // player out).
    public Leadable ForceReleaseAnimal1()
    {
        if (current == null)
        {
            return null;
        }
        Leadable released = current;
        current = null;
        released.StopLeading();
        return released;
    }

    public Leadable ForceReleaseAnimal2()
    {
        if (current2 == null)
        {
            return null;
        }
        Leadable released = current2;
        current2 = null;
        released.StopLeading();
        return released;
    }

    // Crosshair: a small dot in the center of the screen.
    // White normally, green when you're aiming at an animal in reach.
    void OnGUI()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        var prev = GUI.color;
        GUI.color = aimingAtAnimal ? Color.green : new Color(1f, 1f, 1f, 0.7f);
        GUI.DrawTexture(new Rect((Screen.width - size) / 2f, (Screen.height - size) / 2f, size, size), Texture2D.whiteTexture);
        GUI.color = prev;
    }

    const int size = 6;

}

