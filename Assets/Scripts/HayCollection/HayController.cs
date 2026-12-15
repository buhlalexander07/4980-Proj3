using UnityEngine;
using UnityEngine.InputSystem;

public class HayController : MonoBehaviour
{
    // Used AI to understand LeadController and see how it could be applied here
    [SerializeField] 
    private float reachDistance = 3f;
    private EquipmentController equipmentController;

    public int CarriedHay { get; private set; }
    public int PickupCapacity => equipmentController != null && equipmentController.EquippedItem == EquipmentType.Pitchfork ? 2 : 1;
    public BarnHay lookingAtBarn;
    public SupplyHay lookingAtSupply;

    void Awake()
    {
        equipmentController = GetComponent<EquipmentController>();
    }

    void Update()
    {
        lookingAtBarn = null;
        lookingAtSupply = null;

        // Prevent hay interactions while gameplay is paused.
        if (Time.timeScale == 0f)
        {
            return;
        }

        var cam = Camera.main;
        if (cam != null)
        {
            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            Debug.DrawRay(cam.transform.position, cam.transform.forward * 20);
            // Used AI to debug why the barn look at was not registering best
            if (Physics.Raycast(ray, out RaycastHit hoverHit, reachDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                lookingAtBarn = hoverHit.collider.GetComponentInParent<BarnHay>();
                lookingAtSupply = hoverHit.collider.GetComponentInParent<SupplyHay>();
            }
        }
        // Used AI to figure out how to do keyboard input for the new input system
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (CanTakeHay())
            {
                TakeHay();
            }
            else if (CanDepositHay())
            {
                DepositHay();
            }
        }
    }

    /// <summary>
    /// Collects hay from the supply up to the current pickup capacity.
    /// </summary>
    private void TakeHay()
    {
        while (CanTakeHay())
        {
            if (!lookingAtSupply.TakeHay())
            {
                break;
            }

            CarriedHay++;
        }
    }

    /// <summary>
    /// Deposits carried hay until the barn is full
    /// or the player runs out of hay.
    /// </summary>
    private void DepositHay()
    {
        while (CanDepositHay())
        {
            lookingAtBarn.Deposit();
            CarriedHay--;
        }
    }

    public bool CanTakeHay()
    {
        return CarriedHay < PickupCapacity && lookingAtSupply && !lookingAtSupply.IsEmpty();
    }

    public bool CanDepositHay()
    {
        return CarriedHay > 0 && lookingAtBarn && !lookingAtBarn.IsFull();
    }
}
