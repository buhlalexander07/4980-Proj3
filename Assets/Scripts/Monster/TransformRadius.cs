using UnityEngine;

public class TransformRadius : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {    
            GetComponentInParent<MonsterController>()?.ActivateMonsterForm();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {    
            GetComponentInParent<MonsterController>()?.ActivateAnimalForm();
        }
    }
}
