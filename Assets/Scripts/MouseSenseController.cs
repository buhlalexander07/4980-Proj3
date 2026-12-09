using TMPro;
using UnityEngine;

public class MouseSenseController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI mouseSenseText;

    private static float senseMult = 1f;

    public void senseSliderChanged(float senseMult)
    {
        mouseSenseText.text = senseMult.ToString("0.00");
        MouseSenseController.senseMult = senseMult;
    }

    public static float getSenseMult()
    {
        return senseMult;
    }
}
