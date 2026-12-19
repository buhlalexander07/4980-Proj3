using UnityEngine;

// Plays equipment sound effects in response to successful gameplay events
public class EquipmentAudioController : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Lead")]
    [SerializeField] private AudioClip leadClip;
    [SerializeField, Range(0f, 1f)] private float leadAttachVolume = 0.45f;
    [SerializeField, Range(0f, 1f)] private float leadReleaseVolume = 0.25f;

    [Header("Lantern")]
    [SerializeField] private AudioClip lanternClip;
    [SerializeField, Range(0f, 1f)] private float lanternVolume = 0.3f;

    [Header("Pitchfork")]
    [SerializeField] private AudioClip pitchforkThrustClip;
    [SerializeField] private AudioClip pitchforkImpactClip;
    [SerializeField, Range(0f, 1f)] private float pitchforkThrustVolume = 0.45f;
    [SerializeField, Range(0f, 1f)] private float pitchforkImpactVolume = 0.65f;

    [Header("Gun")]
    [SerializeField] private AudioClip gunshotClip;
    [SerializeField, Range(0f, 1f)] private float gunshotVolume = 0.35f;

    private EquipmentController equipmentController;
    private LeadController leadController;
    private PitchforkController pitchforkController;
    private GunController gunController;

    void Awake()
    {
        equipmentController = GetComponent<EquipmentController>();
        leadController = GetComponent<LeadController>();
        pitchforkController = GetComponent<PitchforkController>();
        gunController = GetComponent<GunController>();
    }

    void OnEnable()
    {
        // Listen to successful equipment interactions.
        equipmentController.EquipmentChanged += HandleEquipmentChanged;
        leadController.LeadAttached += HandleLeadAttached;
        leadController.LeadReleased += HandleLeadReleased;
        pitchforkController.PokePerformed += HandlePokePerformed;
        pitchforkController.PokeHit += HandlePokeHit;
        gunController.GunFired += HandleGunFired;
    }

    void OnDisable()
    {
        // Remove subscriptions to prevent duplicate audio playback.
        equipmentController.EquipmentChanged -= HandleEquipmentChanged;
        leadController.LeadAttached -= HandleLeadAttached;
        leadController.LeadReleased -= HandleLeadReleased;
        pitchforkController.PokePerformed -= HandlePokePerformed;
        pitchforkController.PokeHit -= HandlePokeHit;
        gunController.GunFired -= HandleGunFired;
    }

    private void HandleLeadAttached()
    {
        audioSource.PlayOneShot(leadClip, leadAttachVolume);
    }

    private void HandleLeadReleased()
    {
        audioSource.PlayOneShot(leadClip, leadReleaseVolume);
    }

    private void HandleEquipmentChanged(EquipmentType item)
    {
        // Rattle the lantern when it is lifted into view.
        if (item == EquipmentType.Lantern)
        {
            audioSource.PlayOneShot(lanternClip, lanternVolume);
        }
    }

    private void HandlePokePerformed()
    {
        audioSource.PlayOneShot(pitchforkThrustClip, pitchforkThrustVolume);
    }

    private void HandlePokeHit(Collider target)
    {
        // Play a physical impact when contacting an animal or monster.
        if (target.GetComponentInParent<Monster>() != null || target.GetComponentInParent<Leadable>() != null)
        {
            audioSource.PlayOneShot(pitchforkImpactClip, pitchforkImpactVolume);
        }
    }

    private void HandleGunFired(Vector3 shotOrigin)
    {
        audioSource.PlayOneShot(gunshotClip, gunshotVolume);
    }
}
