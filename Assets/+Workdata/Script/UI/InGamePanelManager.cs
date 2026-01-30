using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.SceneManagement.SceneManager;

public class InGamePanelManager : MonoBehaviour
{
    [SerializeField] private GameObject takedownPanel;
    [SerializeField] private GameObject inGameUIPanel;
    [SerializeField] private GameObject settingsPanel;
    
    private AudioSource _sound;
    //public static InGamePanelManager Instance { get; private set; }

    void Awake()
    {
        _sound = GameObject.Find("UISound").GetComponent<AudioSource>();
        /*
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(Instance.gameObject);
            Instance = this;
        }//*/
    }
    
    void Start()
    {
        takedownPanel.SetActive(false);
        inGameUIPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }

    public void SettingsPanel()
    {
        _sound.Play();
        if (settingsPanel.activeInHierarchy)
        {
            settingsPanel.SetActive(false);
            OpenInGameUIPanel();
        }
        else
        {
            settingsPanel.SetActive(true);
            CloseInGameUIPanel();
        }
    }
    public void OpenWin()
    {
        SceneManager.LoadScene("WinScene");
    }
    public void OpenTakedownPanel()
    {
        takedownPanel.SetActive(true);
    }
    public void CloseTakedownPanel()
    {
        takedownPanel.SetActive(false);
    }
    public void OpenLose()
    {
        SceneManager.LoadScene("LoseScene");
    }
    public void MainMenu()
    {
        _sound.Play();
        SceneManager.LoadScene("MainMenu");
    }
    public void RestartLevel()
    {
        _sound.Play();
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            Time.timeScale = 1f;
            Scene currentScene = GetActiveScene();
            LoadScene(currentScene.name);
        }
        else
        {
            SceneManager.LoadScene("MainLevel_1");
        }
    }
    public void OpenInGameUIPanel()
    {
        inGameUIPanel.SetActive(true);
    }
    public void CloseInGameUIPanel()
    {
        inGameUIPanel.SetActive(false);
    }
    
}
