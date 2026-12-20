using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MonsterController : MonoBehaviour
{
    [SerializeField] GameObject monsterBehaviorsPrefab;
    [SerializeField] GameObject monsterFormPrefab;

    [SerializeField] Vector3 instantiationLocation;
    [SerializeField] List<GameObject> imitationTransformations;
    [SerializeField] GameObject playerObj;

    [Header("Barn safe zone")]
    [SerializeField] private Transform barn;
    private GameObject monster;
    private GameObject activeAnimalForm;
    private GameObject monsterForm;
    private bool transformed;

    [Header("Monster active radii")]
    [SerializeField] private float attackRadius;
    [SerializeField] private float transformRadius;
    private GameObject transformSphere;
    [SerializeField] AudioClip monsterScream;

    public float RevealDistance => transformRadius;

    void Start()
    {
        monster = Instantiate(monsterBehaviorsPrefab, Vector3.zero, Quaternion.identity, transform);
        
        monster.GetComponent<MonsterStalking>()?.SetTrackedObject(playerObj);
        monster.GetComponent<MonsterStalking>()?.SetBarnArea(barn);
        monster.GetComponent<MonsterAmbush>()?.SetBarnArea(barn);
        monster.GetComponent<MonsterAmbush>()?.SetLeadController(playerObj.GetComponent<LeadController>());
        monster.GetComponent<Monster>()?.SetPlayer(playerObj);
        monster.AddComponent<MonsterWeaponReaction>();
        monsterForm = Instantiate(monsterFormPrefab, Vector3.zero, Quaternion.identity, monster.transform);
        monsterForm.SetActive(false);
        foreach (GameObject imitation in imitationTransformations)
        {
            Instantiate(imitation, Vector3.zero, Quaternion.identity, monster.transform).SetActive(false);
        }
        monster.GetComponent<SphereCollider>().radius = attackRadius;

        // Monsters with an ambush controller manage their own transformations.
        if (!monster.TryGetComponent<MonsterAmbush>(out _))
        {
            transformSphere = new GameObject("Transformation Sphere");

            transformSphere.AddComponent<SphereCollider>().isTrigger = true;
            transformSphere.GetComponent<SphereCollider>().radius = transformRadius;
            transformSphere.AddComponent<TransformRadius>();

            transformSphere.transform.SetParent(transform);
            transformSphere.SetActive(false);
        }

        transformed = true;
        monster.SetActive(false);
    }

    void Update()
    {
        if (transformSphere != null)
        {
            transformSphere.transform.position = monster.transform.position;
        }
    }

    public void SetImitationTransformation(string formName)
    {
        foreach (Transform form in monster.transform)
        {
            if (form.gameObject.GetComponent<MonsterTransform>()?.GetAnimalName() == formName)
            {
                if (!monster.activeInHierarchy || !activeAnimalForm)
                {
                    ActivateMonster();
                }
                else
                {
                    activeAnimalForm.SetActive(false);
                }
                activeAnimalForm = form.gameObject;
                if (transformed)
                {
                    activeAnimalForm.SetActive(true);
                }
            }
        }
            // MonsterTransform temp;

            // if (animalType.TryGetComponent<MonsterTransform>(out temp))
            // {
            //     if (temp.GetAnimalName() == animal)
            //     {
            //         if (activeAnimalForm)
            //         {
            //             Vector3 oldPos = activeAnimalForm.transform.position;
            //             Quaternion oldRot = activeAnimalForm.transform.rotation;
            //             Destroy(activeAnimalForm);
            //             activeAnimalForm = Instantiate(animalType, oldPos, oldRot, transform);
            //         }
            //         else
            //         {
            //             activeAnimalForm = Instantiate(animalType, Vector3.zero, Quaternion.identity, transform);
            //         }
            //         activeAnimalForm.GetComponent<AnimalImitator>()?.SetTrackedObject(playerObj);
            //         activeAnimalForm.GetComponent<Monster>()?.SetPlayer(playerObj);
            //     }
                
            // }
    }

    public void ActivateMonsterForm()
    {
        // Do not reveal an already revealed monster.
        if (!transformed || activeAnimalForm == null)
        {
            return;
        }

        activeAnimalForm.SetActive(false);
        monsterForm.SetActive(true);
        transformed = false;

        monster.GetComponent<Animator>().SetBool("isAngry", true);
        monster.GetComponent<AudioSource>().PlayOneShot(monsterScream, 1.0f);
    }

    public void ActivateAnimalForm()
    {
        // Do not disguise an already disguised monster.
        if (transformed || activeAnimalForm == null)
        {
            return;
        }

        activeAnimalForm.SetActive(true);
        monsterForm.SetActive(false);
        transformed = true;

        monster.GetComponent<Animator>().SetBool("isAngry", false);
    }

    public void ChangeForm()
    {

        // Logic for particles/form morphing here
        activeAnimalForm.SetActive(!transformed);
        monsterForm.SetActive(transformed);
        transformed = !transformed;

        // if (transformed)
        // {
        //     monster.transform.position = activeAnimalForm.transform.position;
        //     activeAnimalForm.transform.position = instantiationLocation;
        //     activeAnimalForm.SetActive(false);
        //     monster.SetActive(true);
        // }
        // else
        // {
        //     activeAnimalForm.transform.position = monster.transform.position;
        //     monster.transform.position = instantiationLocation;
        //     monster.SetActive(false);
        //     activeAnimalForm.SetActive(true);
        // }
    }

    public void ActivateMonster()
    {
        monster.transform.position = Vector3.zero;
        monster.SetActive(true);

        if (transformSphere != null)
        {
            transformSphere.SetActive(true);
        }
    }

    public void DeactivateMonster()
    {
        monster.transform.position = Vector3.zero;
        monster.SetActive(false);

        if (transformSphere != null)
        {
            transformSphere.SetActive(false);
        }
    }
}
