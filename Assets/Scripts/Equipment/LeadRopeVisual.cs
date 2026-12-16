using UnityEngine;

// Displays a visual rope between a led animal and its leader.
// Uses a LineRenderer to connect their positions with a slight downward curve.
[DisallowMultipleComponent]
[RequireComponent(typeof(Leadable), typeof(LineRenderer))]

public class LeadRopeVisual : MonoBehaviour
{
    [Header("Rope Endpoints")]
    [SerializeField] private Vector3 playerOffset = new Vector3(0.25f, 1.2f, 0.15f);
    [SerializeField] private Vector3 animalOffset = new Vector3(0f, 0.8f, 0.7f);

    [Header("Rope Shape")]
    [SerializeField, Min(0f)] private float sag = 0.15f;

    private const int segments = 12;

    private Leadable leadable;
    private LineRenderer lineRenderer;

    void Awake()
    {
        leadable = GetComponent<Leadable>();
        lineRenderer = GetComponent<LineRenderer>();

        // Rope endpoints are calculated in world space.
        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = segments + 1;

        // Animals start without a visible rope.
        lineRenderer.enabled = false;
    }

    void LateUpdate()
    {
        Transform leader = leadable.Leader;

        // Hide the rope whenever the animal is no longer being led.
        if (leader == null)
        {
            lineRenderer.enabled = false;
            return;
        }

        UpdateRope(leader);
        lineRenderer.enabled = true;
    }

    void OnDisable()
    {
        lineRenderer.enabled = false;
    }

    /// <summary>
    /// Updates the rope endpoints and adds a slight downward curve.
    /// </summary>
    private void UpdateRope(Transform leader)
    {
        Vector3 start = leader.TransformPoint(playerOffset);
        Vector3 end = transform.TransformPoint(animalOffset);

        // Reduce the sag when the endpoints are close together.
        float ropeSag = Mathf.Min(sag, Vector3.Distance(start, end) * 0.15f);

        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            Vector3 point = Vector3.Lerp(start, end, t);

            // Sag is strongest at the midpoint and zero at both endpoints.
            point.y -= 4f * ropeSag * t * (1f - t);

            lineRenderer.SetPosition(i, point);
        }
    }
}
