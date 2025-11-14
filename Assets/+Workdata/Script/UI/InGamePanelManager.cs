using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InGamePanelManager : MonoBehaviour
{
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject takedownPanel;
    [SerializeField] private GameObject inGameUIPanel;
    [SerializeField] private Button closeLosePanelButton;
    [SerializeField] private Button closeWinPanelButton;
    void Start()
    {
        losePanel.SetActive(false);
        winPanel.SetActive(false);
        takedownPanel.SetActive(false);
        inGameUIPanel.SetActive(true);
        closeLosePanelButton.onClick.AddListener(RestartLevel);
        closeWinPanelButton.onClick.AddListener(RestartLevel);
    }

    public void OpenWinPanel()
    {
        Time.timeScale = 0f;
        winPanel.SetActive(true);
        takedownPanel.SetActive(false);
        inGameUIPanel.SetActive(false);
    }

    public void CloseWinPanel()
    {
        Time.timeScale = 1f;
        winPanel.SetActive(false);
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
        losePanel.SetActive(true);
        takedownPanel.SetActive(false);
        inGameUIPanel.SetActive(false);
        Time.timeScale = 0f;
    }

    public void CloseLosePanel()
    {
        losePanel.SetActive(false);
        Time.timeScale = 1f;
    }
    
    public void RestartLevel()
    { 
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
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
