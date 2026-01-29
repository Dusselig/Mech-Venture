using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.SceneManagement.SceneManager;

public class InGamePanelManager : MonoBehaviour
{
    [SerializeField] private GameObject takedownPanel;
    [SerializeField] private GameObject inGameUIPanel;
    void Start()
    {
        takedownPanel.SetActive(false);
        inGameUIPanel.SetActive(true);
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

    public void OpenLosePanel()
    {
        SceneManager.LoadScene("LoseScene");
    }
    
    public void RestartLevel()
    {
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
