using Unity.VisualScripting;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    [SerializeField] GameObject monsterFormPrefab;
    [SerializeField] Vector3 instantiationLocation;
    private GameObject monster;
    private GameObject activeAnimal;
    private bool transformed;

    void Start()
    {
        monster = (GameObject)Instantiate(monsterFormPrefab, instantiationLocation, Quaternion.identity);
        transformed = true;
    }

    public void SetImitationTransformation(MonsterTransform animal)
    {
        MonsterTransform temp;
        if (TryGetComponent<MonsterTransform>(out temp))
        {
            Destroy(temp);
        }
        if (activeAnimal != null)
        {
            Destroy(activeAnimal);
        }
        monster.AddComponent(animal.GetType());
        activeAnimal = (GameObject)Instantiate(monsterFormPrefab, instantiationLocation, Quaternion.identity);
    }

    public void ChangeForm()
    {

        // Logic for particles/form morphing here

        if (transformed)
        {
            monster.transform.position = activeAnimal.transform.position;
            activeAnimal.transform.position = instantiationLocation;
        }
        else
        {
            activeAnimal.transform.position = monster.transform.position;
            monster.transform.position = instantiationLocation;
        }
        transformed = !transformed;
    }
}
