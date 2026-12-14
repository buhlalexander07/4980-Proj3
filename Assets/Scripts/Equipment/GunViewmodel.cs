using System.Collections;
using UnityEngine;

// Animates the first-person gun when the player fires.
public class GunViewmodel : MonoBehaviour
{
    [SerializeField] private float recoilDistance = 0.06f;
    [SerializeField] private float recoilAngle = 12f;
    [SerializeField] private float recoilDuration = 0.05f;
    [SerializeField] private float recoveryDuration = 0.20f;

    private GunController gunController;
    private Vector3 restingPosition;
    private Quaternion restingRotation;

    void Awake()
    {
        // Find the existing gun gameplay controller.
        gunController = GetComponentInParent<GunController>();

        // Remember the original resting pose.
        restingPosition = transform.localPosition;
        restingRotation = transform.localRotation;
    }

    void OnEnable()
    {
        gunController.GunFired += PlayRecoil;
    }

    void OnDisable()
    {
        gunController.GunFired -= PlayRecoil;

        // Restore the resting pose when switching equipment.
        StopAllCoroutines();
        transform.localPosition = restingPosition;
        transform.localRotation = restingRotation;
    }

    /// <summary>
    /// Starts the recoil animation when the gun fires.
    /// </summary>
    /// <param name="shotOrigin"> The gunshot's world position, unused by the viewmodel.</param>
    private void PlayRecoil(Vector3 shotOrigin)
    {
        StopAllCoroutines();
        StartCoroutine(AnimateRecoil());
    }

    /// <summary>
    /// Kicks the gun backward and upward before recovering.
    /// </summary>
    /// <returns></returns>
    private IEnumerator AnimateRecoil()
    {
        Vector3 recoilPosition = restingPosition + Vector3.back * recoilDistance;

        Quaternion recoilRotation = restingRotation * Quaternion.Euler(-recoilAngle, 0f, 0f);

        yield return MoveTo(recoilPosition, recoilRotation, recoilDuration);

        yield return MoveTo(restingPosition, restingRotation, recoveryDuration);
    }

    /// <summary>
    /// Interpolates the gun toward a target position and rotation.
    /// </summary>
    /// <param name="targetPosition"></param>
    /// <param name="targetRotation"></param>
    /// <param name="duration"></param>
    /// <returns></returns>
    private IEnumerator MoveTo(Vector3 targetPosition, Quaternion targetRotation, float duration)
    {
        Vector3 startPosition = transform.localPosition;
        Quaternion startRotation = transform.localRotation;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;

            transform.localPosition = Vector3.Lerp(startPosition, targetPosition, progress);

            transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, progress);

            yield return null;
        }

        // Finish at the exact target pose.
        transform.localPosition = targetPosition;
        transform.localRotation = targetRotation;
    }
}
