using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;

    [SerializeField] private int pitchforkPrice;
    [SerializeField] private GameObject pitchforkListing;

    [SerializeField] private int gunPrice;
    [SerializeField] private GameObject gunListing;

    [SerializeField] private int lanternBrightnessPrice;
    [SerializeField] private GameObject lanternListing;

    [SerializeField] private int multiLeadPrice;
    [SerializeField] private GameObject multiLeadListing;

    [SerializeField] private int stakedLeadPrice;
    [SerializeField] private GameObject stakedLeadListing;

    [SerializeField] private int noEscapePrice;
    [SerializeField] private GameObject noEscapeListing;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameManager.instance.hasPitchforkUpgrade)
        {
            pitchforkListing.SetActive(false);
        } else
        {
            pitchforkListing.GetComponentInChildren<TextMeshProUGUI>().text += $"{pitchforkPrice}";
        }

        if (GameManager.instance.hasGunUpgrade)
        {
            gunListing.SetActive(false);
        }
        else
        {
            gunListing.GetComponentInChildren<TextMeshProUGUI>().text += $"{gunPrice}";
        }

        if (GameManager.instance.hasLampBrightUpgrade)
        {
            lanternListing.SetActive(false);
        }
        else
        {
            lanternListing.GetComponentInChildren<TextMeshProUGUI>().text += $"{lanternBrightnessPrice}";
        }

        if (GameManager.instance.hasMultiLead)
        {
            multiLeadListing.SetActive(false);
        }
        else
        {
            multiLeadListing.GetComponentInChildren<TextMeshProUGUI>().text += $"{noEscapePrice}";
        }

        if (GameManager.instance.hasStakedLead)
        {
            stakedLeadListing.SetActive(false);
        }
        else
        {
            stakedLeadListing.GetComponentInChildren<TextMeshProUGUI>().text += $"{stakedLeadPrice}";
        }

        if (GameManager.instance.hasNoEscapeUpgrade)
        {
            noEscapeListing.SetActive(false);
        }
        else
        {
            noEscapeListing.GetComponentInChildren<TextMeshProUGUI>().text += $"{noEscapePrice}";
        }
    }

    // Update is called once per frame
    void Update()
    {
        moneyText.text = $"Money: ${GameManager.instance.money}";
    }

    public void buyItem(int item)
    {
        switch (item)
        {
            case 0:
                if (!GameManager.instance.hasPitchforkUpgrade && GameManager.instance.money >= pitchforkPrice)
                {
                    GameManager.instance.hasPitchforkUpgrade = true;
                    pitchforkListing.SetActive(false);
                    GameManager.instance.money -= pitchforkPrice;
                }
                break;
            case 1:
                if (!GameManager.instance.hasGunUpgrade && GameManager.instance.money >= gunPrice)
                {
                    GameManager.instance.hasGunUpgrade = true;
                    gunListing.SetActive(false);
                    GameManager.instance.money -= gunPrice;
                }
                break;
            case 2:
                if (!GameManager.instance.hasLampBrightUpgrade && GameManager.instance.money >= lanternBrightnessPrice)
                {
                    GameManager.instance.hasLampBrightUpgrade = true;
                    lanternListing.SetActive(false);
                    GameManager.instance.money -= lanternBrightnessPrice;
                }
                break;
            case 3:
                if (!GameManager.instance.hasMultiLead && GameManager.instance.money >= multiLeadPrice)
                {
                    GameManager.instance.hasMultiLead = true;
                    multiLeadListing.SetActive(false);
                    GameManager.instance.money -= multiLeadPrice;
                }
                break;
            case 4:
                if (!GameManager.instance.hasStakedLead && GameManager.instance.money >= stakedLeadPrice)
                {
                    GameManager.instance.hasPitchforkUpgrade = true;
                    stakedLeadListing.SetActive(false);
                    GameManager.instance.money -= pitchforkPrice;
                }
                break;
            case 5:
                if (!GameManager.instance.hasNoEscapeUpgrade && GameManager.instance.money >= noEscapePrice)
                {
                    GameManager.instance.hasNoEscapeUpgrade = true;
                    noEscapeListing.SetActive(false);
                    GameManager.instance.money -= noEscapePrice;
                }
                break;
        }
    }
}
