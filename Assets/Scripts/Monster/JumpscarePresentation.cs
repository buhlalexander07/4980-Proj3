using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Coordinates the camera-relative jumpscare, knockdown,
// blackout, and recovery independently of gameplay punishment.
public class JumpscarePresentation : MonoBehaviour
{
    [Header("Jumpscare Settings")]
    [SerializeField] private Animator jumpscareAnimator;
    [SerializeField, Min(0.01f)] private float duration = 0.7f;
    [SerializeField, Min(0f)] private float impactDelay = 0.3f;
    [SerializeField, Min(0f)] private float anticipationDuration = 0.55f;
    [SerializeField, Range(0f, 1f)] private float anticipationSpeed = 0.35f;

    [Header("Camera Knockdown")]
    [SerializeField, Min(0f)] private float knockdownDistance = 0.85f;
    [SerializeField] private float knockdownPitch = -35f;
    [SerializeField, Min(0.01f)] private float fallDuration = 0.22f;
    [SerializeField, Min(0.01f)] private float recoveryDuration = 0.45f;

    [Header("Jumpscare Audio")]
    [SerializeField] private AudioSource jumpscareAudioSource;
    [SerializeField] private AudioClip stingerClip;
    [SerializeField] private AudioClip impactClip;
    [SerializeField, Range(0f, 1f)] private float stingerVolume = 0.7f;
    [SerializeField, Range(0f, 1f)] private float impactVolume = 0.8f;

    [Header("Gameplay Visuals")]
    [SerializeField] private GameObject equipmentViewmodels;

    private Canvas hudCanvas;
    private bool hudWasEnabled;
    private bool equipmentWasActive;

    private PlayerController playerController;
    private Knockout knockout;

    private Behaviour[] lockedInputs;
    private bool[] previousInputStates;

    private Vector3 originalCameraPosition;
    private Quaternion originalCameraRotation;
    private float previousTimeScale;

    private Coroutine playback;

    public bool IsAttackInProgress { get; private set; }

    // Play only the visual presentation for testing.
    public void Play()
    {
        if (!CanStartPlayback())
        {
            return;
        }

        playback = StartCoroutine(PlayJumpscare());
    }

    // Start a complete knockout if no presentation is underway.
    public bool TryPlayAttack(float blackoutHold)
    {
        if (!CanStartPlayback())
        {
            return false;
        }

        playerController = GetComponentInParent<PlayerController>();

        knockout = FindFirstObjectByType<Knockout>(FindObjectsInactive.Include);

        if (playerController == null || knockout == null || knockout.topLid == null || knockout.bottomLid == null)
        {
            Debug.LogError("Jumpscare: Missing required attack references.", this);
            return false;
        }

        if (playerController.isKnockedBack)
        {
            return false;
        }

        IsAttackInProgress = true;

        playback = StartCoroutine(PlayAttack(blackoutHold));

        return true;
    }

    // Prevent overlapping or invalid presentations.
    private bool CanStartPlayback()
    {
        return isActiveAndEnabled &&
               Time.timeScale > 0f &&
               playback == null &&
               jumpscareAnimator != null &&
               jumpscareAnimator.gameObject.scene.IsValid();
    }

    // Play the standalone visual preview.
    private IEnumerator PlayJumpscare()
    {
        HideGameplayVisuals();
        ShowMonster();

        yield return new WaitForSecondsRealtime(duration);

        HideMonster();
        RestoreGameplayVisuals();

        playback = null;
    }

    // Play the complete attack, blackout, and recovery sequence.
    private IEnumerator PlayAttack(float blackoutHold)
    {
        LockGameplay();
        HideGameplayVisuals();
        ShowMonster();

        // Startle the player as the monster appears.
        jumpscareAudioSource.PlayOneShot(stingerClip, stingerVolume);

        // Build anticipation by slowing the monster's initial windup.
        jumpscareAnimator.speed = anticipationSpeed;

        yield return new WaitForSecondsRealtime(anticipationDuration);

        // Resume full animation speed for a fast, powerful strike.
        jumpscareAnimator.speed = 1f;

        // Account for animation progress during the anticipation phase.
        float remainingImpactDelay = Mathf.Max(0f, impactDelay - anticipationDuration * anticipationSpeed);

        yield return new WaitForSecondsRealtime(remainingImpactDelay);

        // Emphasize the strike before the camera falls.
        jumpscareAudioSource.PlayOneShot(impactClip, impactVolume);

        // Lower and tilt the camera to simulate being knocked down.
        Vector3 fallenPosition = originalCameraPosition + Vector3.down * knockdownDistance;

        Quaternion fallenRotation = Quaternion.Euler(knockdownPitch, 0f, 0f);

        yield return MoveCamera(
            fallenPosition,
            fallenRotation,
            fallDuration
        );

        // Close the eyelids before hiding the monster.
        knockout.PassOut();

        yield return new WaitUntil(() => knockout.IsFullyClosed);

        HideMonster();

        // Silence the jumpscare audio once the player loses consciousness.
        jumpscareAudioSource.Stop();

        // Remain unconscious without consuming gameplay time.
        yield return new WaitForSecondsRealtime(blackoutHold);

        // Regain consciousness while still knocked down.
        knockout.WakeUp();

        yield return new WaitUntil(() => knockout.IsFullyOpen);

        // Visibly get back up before restoring gameplay.
        yield return MoveCamera(
            originalCameraPosition,
            originalCameraRotation,
            recoveryDuration
        );

        RestoreGameplayVisuals();
        UnlockGameplay();

        IsAttackInProgress = false;
        playback = null;
    }

    // Move the camera independently of the player's physical position.
    private IEnumerator MoveCamera(Vector3 targetPosition, Quaternion targetRotation, float moveDuration)
    {
        Vector3 startPosition = transform.localPosition;
        Quaternion startRotation = transform.localRotation;

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / moveDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localPosition = Vector3.Lerp(startPosition, targetPosition, t);

            transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        transform.localPosition = targetPosition;
        transform.localRotation = targetRotation;
    }

    // Pause gameplay and temporarily suspend player inputs.
    private void LockGameplay()
    {
        originalCameraPosition = transform.localPosition;
        originalCameraRotation = transform.localRotation;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        playerController.isKnockedBack = true;

        lockedInputs = new Behaviour[]
        {
            playerController,
            playerController.GetComponent<LeadController>(),
            playerController.GetComponent<EquipmentLeadTestInput>(),
            playerController.GetComponent<EquipmentPickupController>(),
            playerController.GetComponent<PitchforkController>(),
            playerController.GetComponent<GunController>(),
            playerController.GetComponent<HayController>()
        };

        previousInputStates = new bool[lockedInputs.Length];

        for (int i = 0; i < lockedInputs.Length; i++)
        {
            if (lockedInputs[i] != null)
            {
                previousInputStates[i] = lockedInputs[i].enabled;
                lockedInputs[i].enabled = false;
            }
        }
    }

    // Restore the camera, player inputs, and gameplay clock.
    private void UnlockGameplay()
    {
        transform.localPosition = originalCameraPosition;
        transform.localRotation = originalCameraRotation;

        if (lockedInputs != null)
        {
            for (int i = 0; i < lockedInputs.Length; i++)
            {
                if (lockedInputs[i] != null)
                {
                    lockedInputs[i].enabled = previousInputStates[i];
                }
            }
        }

        if (playerController != null)
        {
            playerController.isKnockedBack = false;
        }

        Time.timeScale = previousTimeScale;
    }

    // Restart the animation from the beginning on every playback.
    private void ShowMonster()
    {
        jumpscareAnimator.gameObject.SetActive(true);
        jumpscareAnimator.speed = 1f;
        jumpscareAnimator.Play("Jumpscare", 0, 0f);
    }

    private void HideMonster()
    {
        jumpscareAnimator.gameObject.SetActive(false);
    }

    // Hide the HUD and equipment without changing gameplay state.
    private void HideGameplayVisuals()
    {
        PlayerHUD playerHUD = GetComponentInParent<PlayerHUD>();

        hudCanvas = playerHUD != null ? playerHUD.HUDCanvas : null;

        if (hudCanvas != null)
        {
            hudWasEnabled = hudCanvas.enabled;
            hudCanvas.enabled = false;
        }

        if (equipmentViewmodels != null)
        {
            equipmentWasActive = equipmentViewmodels.activeSelf;
            equipmentViewmodels.SetActive(false);
        }
    }

    // Restore the visibility that existed before the jumpscare.
    private void RestoreGameplayVisuals()
    {
        if (hudCanvas != null)
        {
            hudCanvas.enabled = hudWasEnabled;
        }

        if (equipmentViewmodels != null)
        {
            equipmentViewmodels.SetActive(equipmentWasActive);
        }
    }

    // Clean up if the presentation is disabled during playback.
    void OnDisable()
    {
        if (jumpscareAudioSource != null)
        {
            jumpscareAudioSource.Stop();
        }

        if (playback != null)
        {
            StopCoroutine(playback);
            RestoreGameplayVisuals();
            playback = null;
        }

        if (jumpscareAnimator != null)
        {
            HideMonster();
        }

        if (IsAttackInProgress)
        {
            if (knockout != null)
            {
                knockout.ResetEyes();
            }

            UnlockGameplay();
            IsAttackInProgress = false;
        }
    }

#if UNITY_EDITOR
    [Header("Debug Settings")]
    [SerializeField] private bool enableDebugTrigger = false;

    void Update()
    {
        if (!enableDebugTrigger || Time.timeScale == 0f)
        {
            return;
        }

        var keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return;
        }

        if (keyboard.f11Key.wasPressedThisFrame)
        {
            Play();
        }
        else if (keyboard.f12Key.wasPressedThisFrame)
        {
            TryPlayAttack(3f);
        }
    }
#endif
}
