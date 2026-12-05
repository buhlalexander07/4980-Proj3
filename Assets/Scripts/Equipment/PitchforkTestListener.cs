using UnityEngine;

// Temporarily verifies that pitchfork hit events
// are being received with the correct target.
public class PitchforkTestListener : MonoBehaviour
{
    private PitchforkController pitchforkController;

    void Awake()
    {
        pitchforkController = GetComponent<PitchforkController>();
    }

    void OnEnable()
    {
        pitchforkController.PokeHit += OnPokeHit;
    }

    void OnDisable()
    {
        pitchforkController.PokeHit -= OnPokeHit;
    }

    private void OnPokeHit(Collider target)
    {
        Debug.Log("Pitchfork hit: " + target.name);
    }
}
