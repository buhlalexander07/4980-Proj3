using Unity.VisualScripting;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    [SerializeField] GameObject monsterFormPrefab;
    [SerializeField] Vector3 instantiationLocation;
    private GameObject monster;

    void Start()
    {
        if (monsterFormPrefab == null)
        {
            gameObject.SetActive(false);
        }
        monster = (GameObject)Instantiate(monsterFormPrefab, instantiationLocation, Quaternion.identity);
    }

    public void SetImitationTransformation(MonsterTransform animal)
    {
        MonsterTransform temp;
        if (TryGetComponent<MonsterTransform>(out temp))
        {
            Destroy(temp);
        }
        monster.AddComponent(animal.GetType());
    }
}
