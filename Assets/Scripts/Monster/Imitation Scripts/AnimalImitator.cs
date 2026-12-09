using UnityEngine;

public abstract class AnimalImitator : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] protected GameObject trackedObject;

    public void SetTrackedObject(GameObject obj)
    {
        trackedObject = obj;
    }
}
