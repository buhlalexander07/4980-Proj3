using UnityEngine;

public class SupplyHay : MonoBehaviour
{
    // Used AI for reviewing and consulation on UML diagram before starting hay collection related work
    [SerializeField]
    private int amountHay = 5;

    public bool IsEmpty()
    {
        return amountHay <= 0;
    }

    public bool TakeHay()
    {
        if (amountHay > 0)
        {
            amountHay -= 1;
            return true;
        } else
        {
            return false;
        }
    }

    public int GetHayAmount()
    {
        return amountHay;
    }
}
