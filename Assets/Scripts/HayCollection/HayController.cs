using UnityEngine;
using UnityEngine.InputSystem;

public class HayController : MonoBehaviour
{
    // Used AI to understand LeadController and see how it could be applied here
    [SerializeField] 
    private float reachDistance = 3f;
    public bool hasHay = false;
    public BarnHay lookingAtBarn;
    public SupplyHay lookingAtSupply;

    void Update()
    {
        lookingAtBarn = null;
        lookingAtSupply = null;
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
                hasHay = true;
                lookingAtSupply.TakeHay();
            }
            else if (CanDepositHay())
            {
                hasHay = false;
                lookingAtBarn.Deposit();
            }
        }
    }

    public bool CanTakeHay()
    {
        return !hasHay && lookingAtSupply && !lookingAtSupply.IsEmpty();
    }

    public bool CanDepositHay()
    {
        return hasHay && lookingAtBarn && ! lookingAtBarn.IsFull();
    }
}
