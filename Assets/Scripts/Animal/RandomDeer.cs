using UnityEngine;

public class RandomDeer : MonoBehaviour
{
    [SerializeField] GameObject deerModel;
    [SerializeField] GameObject trackedObject;
    [SerializeField] Vector3 initializationLocation;
    
    [SerializeField] int maxDeers;
    [SerializeField] float maxRenderRadius;
    [SerializeField] float deerWanderChance;
    // private GameObject trackerObjDetectSphere;
    
    // private List<GameObject> deers;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject currDeer;
        RealDeerWandering wanderScript;
        for (int i = 0; i < maxDeers; i++)
        {
            currDeer = Instantiate(deerModel, initializationLocation, Quaternion.identity, transform);
            if (currDeer.TryGetComponent<RealDeerWandering>(out wanderScript))
            {
                wanderScript.SetTrackedObject(trackedObject);
                wanderScript.SetWanderChance(deerWanderChance);
                wanderScript.SetWanderRadius(maxRenderRadius);
            }
        }
        // trackerObjDetectSphere = new GameObject("DeerSpawnTracker");
        // SphereCollider detectCollider = trackerObjDetectSphere.AddComponent<SphereCollider>();
        // trackerObjDetectSphere.AddComponent<ChildObjectTriggerHelper>();
        // detectCollider.isTrigger = true;
        // detectCollider.radius = maxRenderRadius;
        // trackerObjDetectSphere.transform.SetParent(transform);
    }

    // Update is called once per frame
    // void Update()
    // {
    //     trackerObjDetectSphere.transform.position = trackedObject.transform.position;
    // }

    // public void HandleOnTriggerExit(Collider other)
    // {
    //     Transform deerTransform = other.transform;
    //     if (deerTransform.IsChildOf(this.transform))
    //     {
    //         Debug.Log("handler fired");
    //         Vector3 spawnDir = Camera.main.transform.forward;
    //         spawnDir.y = 0;
    //         spawnDir.Normalize();
    //         spawnDir = Quaternion.AngleAxis(Random.Range(-90, 90), Vector3.up) * -spawnDir * Random.Range(0.2f * maxRenderRadius, 0.8f * maxRenderRadius);
    //         deerTransform.position = trackedObject.transform.position + new Vector3(spawnDir.x, 0, spawnDir.z);
    //     }
    // }
}
