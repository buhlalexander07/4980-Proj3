using System;
using UnityEngine;

// Attach to any prefab for animal imitations and fill out animal name field. Name is case sensitive.
public class MonsterTransform : MonoBehaviour
{
    [SerializeField] string animalName;

    public string GetAnimalName()
    {
        return animalName;
    }
}
