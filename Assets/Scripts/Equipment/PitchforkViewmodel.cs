using System.Collections;
using UnityEngine;

// Animates the first-person pitchfork when the player pokes.
public class PitchforkViewmodel : MonoBehaviour
{
    [SerializeField] private Vector3 thrustOffset = new Vector3(-0.12f, 0.08f, 0.35f);

    [SerializeField] private float thrustDuration = 0.10f;
    [SerializeField] private float recoveryDuration = 0.20f;

    private PitchforkController pitchforkController;
    private Vector3 restingPosition;

    void Awake()
    {
        // Find the gameplay controller on the player.
        pitchforkController = GetComponentInParent<PitchforkController>();

        // Remember the original position of the viewmodel.
        restingPosition = transform.localPosition;
    }

    void OnEnable()
    {
        pitchforkController.PokePerformed += PlayThrust;
    }

    void OnDisable()
    {
        pitchforkController.PokePerformed -= PlayThrust;

        // Reset the animation when swithching equipment.
        StopAllCoroutines();
        transform.localPosition = restingPosition;
    }

    /// <summary>
    /// Starts a new pitchfork thrust animation.
    /// </summary>
    private void PlayThrust()
    {
        // Interrupt an existing animation before starting another.
        StopAllCoroutines();
        StartCoroutine(AnimateThrust());
    }

    /// <summary>
    /// Moves the pitchfork forward and returns it to rest.
    /// </summary>
    /// <returns></returns>
    private IEnumerator AnimateThrust()
    {
        Vector3 thrustPosition = restingPosition + thrustOffset;

        yield return MoveTo(thrustPosition, thrustDuration);
        yield return MoveTo(restingPosition, recoveryDuration);
    }

    /// <summary>
    /// Interpolates the viewmodel toward a target local position.
    /// </summary>
    /// <param name="target"> The target local position. </param>
    /// <param name="duration"> The movement duration in seconds. </param>
    /// <returns></returns>
    private IEnumerator MoveTo(Vector3 target, float duration)
    {
        Vector3 startPosition = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            transform.localPosition = Vector3.Lerp(startPosition, target, elapsed / duration);

            yield return null;
        }

        // Finish at the exact target position.
        transform.localPosition = target;
    }
}
