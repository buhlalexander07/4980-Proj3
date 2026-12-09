using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    [SerializeField] GameObject monsterFormPrefab;
    [SerializeField] Vector3 instantiationLocation;
    [SerializeField] List<GameObject> imitationTransformations;
    [SerializeField] GameObject playerObj;

    [Header("Barn safe zone")]
    [SerializeField] private Transform barn;
    private GameObject monster;
    private GameObject activeAnimal;
    private bool transformed;

    void Start()
    {
        monster = Instantiate(monsterFormPrefab, Vector3.zero, Quaternion.identity, transform);
        monster.GetComponent<MonsterStalking>()?.SetTrackedObject(playerObj);
        monster.GetComponent<MonsterStalking>()?.SetBarnArea(barn);
        monster.GetComponent<MonsterAmbush>()?.SetBarnArea(barn);
        transformed = true;
        monster.SetActive(false);
    }

    public void SetImitationTransformation(string animal)
    {
        foreach (GameObject animalType in imitationTransformations)
        {
            MonsterTransform temp;

            if (animalType.TryGetComponent<MonsterTransform>(out temp))
            {
                if (temp.GetAnimalName() == animal)
                {
                    if (activeAnimal)
                    {
                        Vector3 oldPos = activeAnimal.transform.position;
                        Quaternion oldRot = activeAnimal.transform.rotation;
                        Destroy(activeAnimal);
                        activeAnimal = Instantiate(animalType, oldPos, oldRot, transform);
                    }
                    else
                    {
                        activeAnimal = Instantiate(animalType, Vector3.zero, Quaternion.identity, transform);
                    }
                    activeAnimal.GetComponent<AnimalImitator>()?.SetTrackedObject(playerObj);
                    activeAnimal.GetComponent<Monster>()?.SetPlayer(playerObj);
                }
                
            }
        }
    }

    public void ChangeForm()
    {

        // Logic for particles/form morphing here

        if (transformed)
        {
            monster.transform.position = activeAnimal.transform.position;
            activeAnimal.transform.position = instantiationLocation;
            activeAnimal.SetActive(false);
            monster.SetActive(true);
        }
        else
        {
            activeAnimal.transform.position = monster.transform.position;
            monster.transform.position = instantiationLocation;
            monster.SetActive(false);
            activeAnimal.SetActive(true);
        }
        transformed = !transformed;
    }
}
