using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    MonsterController controller;
    [SerializeField] string enterEventName;
    [SerializeField] string exitEventName = "Deer";
    void Start()
    {
        controller = GetComponentInParent<MonsterController>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            controller.SetImitationTransformation(enterEventName);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            controller.SetImitationTransformation(exitEventName);
        }
    }
}
