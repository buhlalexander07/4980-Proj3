using TMPro;
using UnityEngine;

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

    [Header("Shop Description Layout")]
    [SerializeField] private float rowSpacing = 90f;
    [SerializeField] private float descriptionX = 620f;
    [SerializeField] private float descriptionWidth = 620f;
    [SerializeField] private float descriptionFontSize = 22f;
    [SerializeField] private float detailsFontSize = 18f;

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
            multiLeadListing.GetComponentInChildren<TextMeshProUGUI>().text += $"{multiLeadPrice}";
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

        // Improve the shop layout and explain each available upgrade.
        ArrangeListings();
        CreateUpgradeDescriptions();
    }

    /// <summary>
    /// Increases the spacing between shop listings while preserving
    /// the vertical center of the original layout.
    /// </summary>
    private void ArrangeListings()
    {
        GameObject[] listings =
        {
            pitchforkListing,
            gunListing,
            lanternListing,
            multiLeadListing,
            stakedLeadListing,
            noEscapeListing
        };

        // Find the vertical center of the existing shop listings.
        float topY = pitchforkListing.GetComponent<RectTransform>().anchoredPosition.y;
        float bottomY = noEscapeListing.GetComponent<RectTransform>().anchoredPosition.y;
        float centerY = (topY + bottomY) / 2f;

        // Distribute the listings evenly around their original center.
        for (int i = 0; i < listings.Length; i++)
        {
            RectTransform rect = listings[i].GetComponent<RectTransform>();

            float offset = ((listings.Length - 1) / 2f - i) * rowSpacing;

            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, centerY + offset);
        }
    }

    /// <summary>
    /// Defines the atmospheric descriptions and mechanical details
    /// for each purchasable upgrade.
    /// </summary>
    private void CreateUpgradeDescriptions()
    {
        CreateDescription(
            pitchforkListing,
            "Fend off monsters at close range and carry twice as much hay.",
            "Unlimited uses · 6s cooldown"
        );

        CreateDescription(
            gunListing,
            "Drive away nearby monsters with the sound of gunfire.",
            "5 shots per day · 15s cooldown"
        );

        CreateDescription(
            lanternListing,
            "A little more light to guide you through the night.",
            "2x light intensity"
        );

        CreateDescription(
            multiLeadListing,
            "Bring more of the herd home in a single trip.",
            "Lead 2 animals at once"
        );

        CreateDescription(
            stakedLeadListing,
            "Keep your livestock where you leave them.",
            "Released animals outside the barn stay in place"
        );

        CreateDescription(
            noEscapeListing,
            "Rest easy knowing your recovered livestock will stay put.",
            "Prevents barn escapes, even without hay"
        );
    }

    /// <summary>
    /// Creates the descriptive text beside an existing shop listing
    /// using the shop's font and shared layout settings.
    /// </summary>
    private void CreateDescription(GameObject listing, string description, string details)
    {
        // Reuse the existing item label's font.
        TextMeshProUGUI itemText = listing.transform.Find("ItemText").GetComponent<TextMeshProUGUI>();

        // Parent the description to the listing so both hide upon purchase.
        GameObject descriptionObject = new GameObject("DescriptionText", typeof(RectTransform));

        descriptionObject.transform.SetParent(listing.transform, false);

        TextMeshProUGUI descriptionText = descriptionObject.AddComponent<TextMeshProUGUI>();

        descriptionText.font = itemText.font;
        descriptionText.fontSharedMaterial = itemText.fontSharedMaterial;
        descriptionText.fontSize = descriptionFontSize;
        descriptionText.color = new Color32(210, 210, 210, 255);
        descriptionText.alignment = TextAlignmentOptions.MidlineLeft;
        descriptionText.raycastTarget = false;
        descriptionText.richText = true;

        // Visually distinguish the mechanical details from the flavor text.
        descriptionText.text = $"{description}\n<size={detailsFontSize}><color=#B4A68C>{details}</color></size>";

        // Position the description to the right of the item name.
        RectTransform rect = descriptionText.rectTransform;

        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(descriptionX, 0f);
        rect.sizeDelta = new Vector2(descriptionWidth, rowSpacing);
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
                    GameManager.instance.hasStakedLead = true;
                    stakedLeadListing.SetActive(false);
                    GameManager.instance.money -= stakedLeadPrice;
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
