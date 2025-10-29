using UnityEngine;
using UnityEngine.SceneManagement;

public class InGamePanelManager : MonoBehaviour
{
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject takedownPanel;
    void Start()
    {
        losePanel.SetActive(false);
        takedownPanel.SetActive(false);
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
}
