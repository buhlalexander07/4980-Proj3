using UnityEngine;

public class GunTestListener : MonoBehaviour
{
    private GunController gunController;

    void Awake()
    {
        gunController = GetComponent<GunController>();
    }

    void OnEnable()
    {
        gunController.GunFired += OnGunFired;
    }

    void OnDisable()
    {
        gunController.GunFired -= OnGunFired;
    }

    private void OnGunFired(Vector3 position)
    {
        Debug.Log("Gun fired at: " + position);
    }
}
