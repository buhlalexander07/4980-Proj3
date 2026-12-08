using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverCanvas : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI cowCount;
    [SerializeField]
    private AnimalRecoveryTracker animalRecoveryTracker;
    void Start()
    {
        cowCount.text = $"Collected {animalRecoveryTracker.RecoveredCount} cows!";
    }
    public void ResetScene()
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
        GameManager.instance.setMoney(GameManager.instance.getMoney() + animalRecoveryTracker.RecoveredCount);
        //SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        GameManager.instance.loadNextScene();
    }
}
