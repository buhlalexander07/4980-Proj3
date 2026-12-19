using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Put this on the PLAYER (same object as LeadController).
// It builds the HUD by itself when the game starts.
public class PlayerHUD : MonoBehaviour
{
    public GlobalTimer timer;
    [SerializeField]
    AnimalRecoveryTracker animalRecoveryTracker;

    [Header("Optional: drag your Pixel Operator font asset here")]
    public TMP_FontAsset pixelFont;

    [Header("PS1 Colors")]
    public Color textColor = new Color(0.85f, 0.82f, 0.74f);   // bone white
    public Color normalColor = new Color(0.85f, 0.82f, 0.74f, 0.6f);
    public Color aimingColor = new Color(0.62f, 0.72f, 0.42f); // sickly green

    LeadController leadController;
    EquipmentController equipmentController;
    HayController hayController;
    GunController gunController;
    PitchforkController pitchforkController;

    // HUD pieces (created in BuildHUD)
    public Canvas HUDCanvas { get; private set; }
    Image crosshair;
    TextMeshProUGUI leadPrompt;
    TextMeshProUGUI timerText;
    TextMeshProUGUI animalCountText;
    TextMeshProUGUI moneyText;
    TextMeshProUGUI hayCountText;
    Image itemIcon;
    TextMeshProUGUI itemNameText;
    TextMeshProUGUI gunAmmoText;
    TextMeshProUGUI weaponStatusText;

    void Awake()
    {
        leadController = GetComponent<LeadController>();
        equipmentController = GetComponent<EquipmentController>();
        hayController = GetComponent<HayController>();
        gunController = GetComponent<GunController>();
        pitchforkController = GetComponent<PitchforkController>();

        animalRecoveryTracker.ProgressChanged += SetAnimalCount;
        BuildHUD();
    }

    void Start()
    {
        moneyText.text = $"Money: {GameManager.instance.money}";
        // Placeholder values
        timerText.text = "--:--";
        leadPrompt.text = "";

        // this line was causing a bug in the build
        // animalCountText.text = "ANIMALS -/-";
        SetAnimalCount(animalRecoveryTracker.RecoveredCount, animalRecoveryTracker.TotalAnimals);

        
        SetEquippedItem(equipmentController.EquippedItem.ToString(), null);
        UpdateWeaponHUD();
        UpdateHayHUD();
    }

    void Update()
    {
        UpdateCrosshair();
        UpdateLeadPrompt();
        SetTimer(timer.GetTargetTime() - timer.GetElapsedTime());
        UpdateWeaponHUD();
        UpdateHayHUD();
    }

    void BuildHUD()
    {
        // Canvas
        GameObject canvasObject = new GameObject("HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        HUDCanvas = canvas;

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = true;
        canvas.sortingOrder = 0; // knockout eyelids (sort order 10) draw on top

        // Low-res 640x360 layout so everything scales up in clean pixel steps
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(640, 360);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;

        Transform hud = canvasObject.transform;

        // Anchors: (0.5, 0.5) = center, (0.5, 1) = top-center, (0, 1) = top-left,   (1, 0) = bottom-right
        crosshair = CreateImage(hud, "Crosshair", new Vector2(0.5f, 0.5f), new Vector2(0, 0), new Vector2(2, 2));
        leadPrompt = CreateText(hud, "LeadPrompt", new Vector2(0.5f, 0.5f), new Vector2(0, -24), new Vector2(300, 20), 16, TextAlignmentOptions.Center);
        timerText = CreateText(hud, "TimerText", new Vector2(0.5f, 1f), new Vector2(0, -20), new Vector2(120, 32), 32, TextAlignmentOptions.Center);
        animalCountText = CreateText(hud, "AnimalCountText", new Vector2(0f, 1f), new Vector2(90, -18), new Vector2(160, 20), 16, TextAlignmentOptions.Left);
        moneyText = CreateText(hud, "moneyText", new Vector2(0f, 1f), new Vector2(90, -40), new Vector2(160, 20), 16, TextAlignmentOptions.Left);
        hayCountText = CreateText(hud, "HayCountText", new Vector2(0f, 1f), new Vector2(90, -62), new Vector2(160, 20), 16, TextAlignmentOptions.Left);
        itemIcon = CreateImage(hud, "ItemIcon", new Vector2(1f, 0f), new Vector2(-40, 52), new Vector2(32, 32));
        itemNameText = CreateText(hud, "ItemNameText", new Vector2(1f, 0f), new Vector2(-40, 20), new Vector2(120, 20), 16, TextAlignmentOptions.Center);

        // Gun ammunition and shared weapon status indicators in the top-right corner
        gunAmmoText = CreateText(hud, "GunAmmoText", new Vector2(1f, 1f), new Vector2(-100, -18), new Vector2(180, 20), 16, TextAlignmentOptions.Right);
        weaponStatusText = CreateText(hud, "WeaponStatusText", new Vector2(1f, 1f), new Vector2(-100, -40), new Vector2(180, 20), 16, TextAlignmentOptions.Right);
    }

    // Makes a UI image (used for the crosshair and item icon)
    Image CreateImage(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);

        Image image = obj.AddComponent<Image>();
        image.raycastTarget = false;

        SetPosition(image.rectTransform, anchor, position, size);
        return image;
    }

    // Makes a UI text object
    TextMeshProUGUI CreateText(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);

        TextMeshProUGUI text = obj.AddComponent<TextMeshProUGUI>();
        if (pixelFont != null)
        {
            text.font = pixelFont;
        }
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = textColor;
        text.raycastTarget = false;

        SetPosition(text.rectTransform, anchor, position, size);
        return text;
    }

    // Places a UI element on the screen
    void SetPosition(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    // Crosshair turns green when aiming at something the player can lead
    void UpdateCrosshair()
    {
        if (leadController.AimingAtAnimal)
        {
            crosshair.color = aimingColor;
        }
        else
        {
            crosshair.color = normalColor;
        }
    }

    // Tells the player how to lead or let go of an animal
    void UpdateLeadPrompt()
    {
        if (leadController.IsLeading)
        {
            // Remind the player to equip the lead before releasing an animal.
            if (equipmentController.EquippedItem == EquipmentType.Lead)
            {
                leadPrompt.text = "RIGHT CLICK ANIMAL TO RELEASE";
            }
            else
            {
                leadPrompt.text = "EQUIP LEAD (1) TO RELEASE";
            }
        }
        else if (leadController.AimingAtAnimal)
        {
            leadPrompt.text = "PRESS LEFT CLICK TO START LEAD";
        }
        else if (hayController != null && hayController.lookingAtSupply)
        {
            if (hayController.CanTakeHay())
            {
                leadPrompt.text = "PRESS E TO TAKE HAY (" + hayController.lookingAtSupply.GetHayAmount() + " Hay)";
            } else
            {
                leadPrompt.text = "(" + hayController.lookingAtSupply.GetHayAmount() + " Hay)";
            }
        }
        else if (hayController != null && hayController.lookingAtBarn)
        {
            if (hayController.CanDepositHay())
            {
                leadPrompt.text = "PRESS E TO DEPOSIT HAY (" + Mathf.CeilToInt(hayController.lookingAtBarn.GetHayAmount()) + " Hay)";
            } else if (hayController.lookingAtBarn.IsFull())
            {
                leadPrompt.text = "CANNOT DEPOSIT, BALE FULL (" + Mathf.CeilToInt(hayController.lookingAtBarn.GetHayAmount()) + " Hay)";
            } else
            {
                // Used AI to figure out how to convert to integer and take ceiling
                leadPrompt.text = "(" + Mathf.CeilToInt(hayController.lookingAtBarn.GetHayAmount()) + " Hay)";
            }
        }
        else
        {
            leadPrompt.text = "";
        }
    }

    /// <summary>
    /// Displays the amount of hay currently carried by the player.
    /// </summary>
    private void UpdateHayHUD()
    {
        // Hide the counter if the player has no hay controller.
        hayCountText.enabled = hayController != null;

        if (hayController == null)
        {
            return;
        }

        // Display the current carried hay count.
        hayCountText.text = $"HAY: {hayController.CarriedHay}";
    }

    /// <summary>
    /// Displays ammunition for the gun and cooldown information
    /// for the currently equipped weapon.
    /// </summary>
    private void UpdateWeaponHUD()
    {
        // Determine which weapon information should be displayed.
        bool showGunHUD = gunController != null && equipmentController.EquippedItem == EquipmentType.Gun;
        bool showPitchforkHUD = pitchforkController != null && equipmentController.EquippedItem == EquipmentType.Pitchfork;

        // Only the gun uses ammunition, but both weapons have a cooldown.
        gunAmmoText.enabled = showGunHUD;
        weaponStatusText.enabled = showGunHUD || showPitchforkHUD;

        if (!showGunHUD && !showPitchforkHUD)
        {
            return;
        }

        // Display gun ammunition and prioritize empty ammunition over cooldown.
        if (showGunHUD)
        {
            gunAmmoText.text = $"AMMO {gunController.CurrentAmmo}/{gunController.MaxAmmo}";

            if (gunController.CurrentAmmo <= 0)
            {
                weaponStatusText.text = "OUT OF AMMO";
                return;
            }
        }

        // Get the remaining cooldown of the currently equipped weapon.
        float cooldownRemaining = showGunHUD ? gunController.CooldownRemaining : pitchforkController.CooldownRemaining;

        // Display whether the weapon is on cooldown or ready to use.
        if (cooldownRemaining > 0f)
        {
            int seconds = Mathf.CeilToInt(cooldownRemaining);
            weaponStatusText.text = $"COOLDOWN: {seconds}s";
        }
        else
        {
            weaponStatusText.text = "READY";
        }
    }

    public void SetTimer(float timeLeft)
    {
        if (timeLeft < 0)
        {
            timeLeft = 0;
        }

        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    // Call this whenever an animal is recovered
    // Example: SetAnimalCount(3, 10) shows "ANIMALS 3/10"
    public void SetAnimalCount(int recovered, int total)
    {
        animalCountText.text = "ANIMALS " + recovered + "/" + total;
    }

    // Gabriel's item system calls this when the player switches items
    public void SetEquippedItem(string itemName, Sprite icon)
    {
        itemNameText.text = itemName.ToUpper();

        if (icon != null)
        {
            itemIcon.sprite = icon;
            itemIcon.enabled = true;
        }
        else
        {
            itemIcon.enabled = false;
        }
    }

    void OnEnable()
    {
        // Listen for changes to the player's equipped item.
        equipmentController.EquipmentChanged += OnEquipmentChanged;
    }

    void OnDisable()
    {
        // Stop listening when the HUD is disabled.
        equipmentController.EquipmentChanged -= OnEquipmentChanged;
    }

    void OnEquipmentChanged(EquipmentType item)
    {
        // Display the currently equipped item's name
        SetEquippedItem(item.ToString(), null);
    }
}
