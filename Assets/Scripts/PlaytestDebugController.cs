using UnityEngine;
using UnityEngine.InputSystem;

// Provides optional editor-only controls for faster playtesting.
// Uses the existing timer and progression systems.
public class PlaytestDebugControler : MonoBehaviour
{
    [Header("Debug Settings")]
    [SerializeField] private bool enableDebugControls = false;
    [SerializeField, Min(0)] private int skipMoney = 100;

#if UNITY_EDITOR
    void Update()
    {
        // Only allow debug controls when enabled during gameplay.
        if (!enableDebugControls || Time.timeScale == 0f)
        {
            return;
        }

        var keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return;
        }

        // Skip the current day when F8 is pressed.
        if (keyboard.f8Key.wasPressedThisFrame)
        {
            SkipDay();
        }
    }

    private void SkipDay()
    {
        GlobalTimer timer = FindFirstObjectByType<GlobalTimer>();

        // Only skip when an active day is available.
        if (timer == null || timer.IsGameOver() || GameManager.instance == null)
        {
            return;
        }

        // Ensure the player has enough money to test shop purchases.
        GameManager.instance.money = Mathf.Max(GameManager.instance.money, skipMoney);

        // Expire the timer without bypassing the progression system.
        timer.SetTargetTime(timer.GetElapsedTime());

        Debug.Log("Debug: Skipped current day");
    }
#endif
}
