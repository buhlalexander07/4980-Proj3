using UnityEngine;

public abstract class MonsterTransform : MonoBehaviour
{
    [SerializeField] GameObject animal_form;
    public abstract void TransformToAnimal(GameObject monster);

    public abstract void TransformToMonster(GameObject monster);
}
