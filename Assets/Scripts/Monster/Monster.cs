using UnityEngine;

// Handles successful monster attacks and their time penalty
// while delegating visual presentation to the player.
public class Monster : MonoBehaviour
{
    [SerializeField] GameObject player;

    public bool Attack(float blackoutHold = 2.5f)
    {
        if (player == null)
        {
            return false;
        }

        JumpscarePresentation presentation = player.GetComponentInChildren<JumpscarePresentation>();

        GlobalTimer timer = FindFirstObjectByType<GlobalTimer>();

        if (presentation == null || timer == null)
        {
            Debug.LogError("Monster: Missing attack references.", this);
            return false;
        }

        if (timer.IsGameOver())
        {
            return false;
        }

        // Reject overlapping attacks before applying any punishment.
        if (!presentation.TryPlayAttack(blackoutHold))
        {
            return false;
        }

        // Stop the transformation shriek if this monster has an AudioSource.
        if (TryGetComponent<AudioSource>(out AudioSource audioSource))
        {
            audioSource.Stop();
        }

        // Preserve the existing 30-second time penalty.
        timer.AddTime();

        return true;
    }

    public void SetPlayer(GameObject playerObj)
    {
        player = playerObj;
    }
}