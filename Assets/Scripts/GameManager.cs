using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int money = 1;

    // Upgrades
    public bool hasLampBrightUpgrade = false;
    public bool hasPitchforkUpgrade = false;
    public bool hasGunUpgrade = false;
    public bool hasMultiLead = false;
    public bool hasStakedLead = false;
    public bool hasNoEscapeUpgrade = false;

    [SerializeField] private List<string> sceneNames;
    private int day = 0;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene(sceneNames[day++]);
    }
}
