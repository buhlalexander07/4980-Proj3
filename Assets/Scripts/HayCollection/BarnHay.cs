using UnityEngine;

public class BarnHay : MonoBehaviour
{
    [SerializeField]
    private AnimalRecoveryTracker animalRecoveryTracker;
    [SerializeField]
    private float maxHay = 2.0f;
    [SerializeField]
    private float drainRate = 0.005f;
    [SerializeField]
    private float amountHay = 0.5f;
    
    void Update()
    {
        int cowCount = animalRecoveryTracker.RecoveredCount;
        // AI helped me come up with this formula
        amountHay -= drainRate * cowCount * Time.deltaTime;
        if (IsEmpty())
        {
            amountHay = 0.0f;
        }
    }

    public bool IsEmpty()
    {
        return amountHay <= 0.0f;
    }

    public void Deposit()
    {
        amountHay += 1;
    }

    public float GetHayAmount()
    {
        return amountHay;
    }

    public float GetCap()
    {
        return maxHay;
    }

    public bool IsFull()
    {
        return amountHay >= maxHay;
    }
}
