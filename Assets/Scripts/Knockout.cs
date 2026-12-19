using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Knockout : MonoBehaviour
{
    [Header("Drag the eyelids here")]
    public RectTransform topLid;
    public RectTransform bottomLid;

    public float closeTime = 0.08f;   // how fast the lids shut
    public float holdTime = 0.15f;    // how long they stay shut (Blink only)
    public float openTime = 0.3f;     // how fast they reopen

    [Header("Setup help")]
    public bool autoFit = true;       // size and place the lids from code
    public bool debugLog = true;      // print lid sizes when the game starts

    float topX;
    float bottomX;
    bool knockedOut = false;
    float travel = 1f;                // how far a lid slides when opening/closing

    // Allows the attack presentation to synchronize with the eyelids.
    public bool IsFullyClosed => Mathf.Approximately(CurrentOpenness(), 0f);
    public bool IsFullyOpen => Mathf.Approximately(CurrentOpenness(), 1f);

    void Awake()
    {
        if (topLid == null || bottomLid == null)
        {
            Debug.LogError("Knockout: topLid / bottomLid not assigned on " + name, this);
            enabled = false;
            return;
        }

        // A lid with no Image, or a clear Image, never shows up.
        PrepareLid(topLid);
        PrepareLid(bottomLid);

        // A canvas with sorting order 0 sits under the HUD, so the blackout
        // could be hidden. Order 10 is what the HUD expects the lids to use.
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = GetComponentInParent<Canvas>();
        }
        if (canvas != null && canvas.sortingOrder < 10)
        {
            canvas.sortingOrder = 10;
            if (debugLog)
            {
                Debug.Log("Knockout: canvas sorting order raised to 10 on " + canvas.name, this);
            }
        }

        Canvas.ForceUpdateCanvases();

        // If the lids were never given a size, set them up ourselves.
        if (autoFit || topLid.rect.height < 1f || bottomLid.rect.height < 1f)
        {
            FitLids();
            Canvas.ForceUpdateCanvases();
        }

        travel = Mathf.Max(1f, topLid.rect.height);

        if (debugLog)
        {
            Debug.Log("Knockout: top lid height = " + topLid.rect.height
                + ", bottom lid height = " + bottomLid.rect.height
                + ", canvas height = " + ParentHeight(), this);
        }

        // remember the horizontal placement (should be 0), then start open
        topX = topLid.anchoredPosition.x;
        bottomX = bottomLid.anchoredPosition.x;
        SetOpen(1f);
    }

    // Test the lids without needing the monster: press K to black out,
    // J to wake up. Only active while debugLog is ticked.
    void Update()
    {
        if (!debugLog || Time.timeScale == 0f)
        {
            return;
        }
        var keys = Keyboard.current;
        if (keys == null)
        {
            return;
        }
        if (keys.kKey.wasPressedThisFrame)
        {
            Debug.Log("Knockout: K pressed - PassOut()", this);
            PassOut();
        }
        if (keys.jKey.wasPressedThisFrame)
        {
            Debug.Log("Knockout: J pressed - WakeUp()", this);
            WakeUp();
        }
    }

    // call this when the player takes damage
    public void Blink()
    {
        if (knockedOut)
        {
            return;
        }
        if (!Ready())
        {
            return;
        }
        StartCoroutine(BlinkCo());
    }

    // lids close and stay closed until WakeUp is called
    public void PassOut()
    {
        if (!Ready())
        {
            return;
        }
        StopAllCoroutines();
        knockedOut = true;
        if (debugLog)
        {
            Debug.Log("Knockout: PassOut on " + name + " - lid height " + topLid.rect.height
                + ", starting y " + topLid.anchoredPosition.y, this);
        }
        StartCoroutine(SlideTo(0f, closeTime));
    }

    public void WakeUp()
    {
        if (!knockedOut)
        {
            return;
        }
        if (!Ready())
        {
            return;
        }
        StopAllCoroutines();
        knockedOut = false;
        StartCoroutine(SlideTo(1f, openTime));
    }

    // Immediately restore the eyelids if a presentation is interrupted.
    public void ResetEyes()
    {
        if (!isActiveAndEnabled || topLid == null || bottomLid == null)
        {
            return;
        }

        StopAllCoroutines();
        knockedOut = false;
        SetOpen(1f);
    }

    // Coroutines cannot run on an inactive object, so turn it on first.
    bool Ready()
    {
        if (!gameObject.activeInHierarchy)
        {
            gameObject.SetActive(true);
        }
        if (!isActiveAndEnabled)
        {
            enabled = true;
        }
        return topLid != null && bottomLid != null;
    }

    // Give a lid an Image and make sure it is solid black.
    void PrepareLid(RectTransform lid)
    {
        Image image = lid.GetComponent<Image>();
        if (image == null)
        {
            image = lid.gameObject.AddComponent<Image>();
            if (debugLog)
            {
                Debug.Log("Knockout: added a missing Image to " + lid.name, this);
            }
        }

        // raycastTarget off so the lid does not block clicking
        image.raycastTarget = false;

        if (image.sprite == null)
        {
            // plain white sprite so the Image has something to draw
            image.color = Color.black;
        }
        else if (image.color.a < 0.99f)
        {
            Color c = image.color;
            c = Color.black;
            image.color = c;
        }
    }

    // Size and anchor both lids so one covers the top half and one the bottom.
    void FitLids()
    {
        float half = ParentHeight() * 0.5f;
        if (half < 1f)
        {
            half = Screen.height * 0.5f;
        }
        half += 2f; // small overlap so no seam shows in the middle

        // top lid: stretched across the top edge, pivot at its own top
        topLid.anchorMin = new Vector2(0f, 1f);
        topLid.anchorMax = new Vector2(1f, 1f);
        topLid.pivot = new Vector2(0.5f, 1f);
        topLid.sizeDelta = new Vector2(0f, half);
        topLid.anchoredPosition = new Vector2(0f, half); // parked above the screen

        // bottom lid: mirrored on the bottom edge
        bottomLid.anchorMin = new Vector2(0f, 0f);
        bottomLid.anchorMax = new Vector2(1f, 0f);
        bottomLid.pivot = new Vector2(0.5f, 0f);
        bottomLid.sizeDelta = new Vector2(0f, half);
        bottomLid.anchoredPosition = new Vector2(0f, -half); // parked below the screen
    }

    // Height of the canvas the lids live on.
    float ParentHeight()
    {
        RectTransform parent = topLid.parent as RectTransform;
        if (parent != null && parent.rect.height > 1f)
        {
            return parent.rect.height;
        }
        return Screen.height;
    }

    IEnumerator BlinkCo()
    {
        yield return SlideTo(0f, closeTime);
        yield return new WaitForSecondsRealtime(holdTime);
        yield return SlideTo(1f, openTime);
    }

    IEnumerator SlideTo(float targetOpen, float time)
    {
        float safeTime = Mathf.Max(0.01f, time);
        float startOpen = CurrentOpenness();
        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / safeTime;
            SetOpen(Mathf.Lerp(startOpen, targetOpen, Mathf.Clamp01(t)));
            yield return null;
        }
        SetOpen(targetOpen);
        if (debugLog)
        {
            Debug.Log("Knockout: lids reached openness " + targetOpen
                + " - top y now " + topLid.anchoredPosition.y, this);
        }
    }

    // 1 = fully open (lids offscreen), 0 = fully shut (screen covered)
    void SetOpen(float openness)
    {
        float y = travel * openness;
        topLid.anchoredPosition = new Vector2(topX, y);
        bottomLid.anchoredPosition = new Vector2(bottomX, -y);
    }

    float CurrentOpenness()
    {
        if (travel < 1f)
        {
            return 1f; // avoids dividing by zero
        }
        return Mathf.Clamp01(topLid.anchoredPosition.y / travel);
    }
}

