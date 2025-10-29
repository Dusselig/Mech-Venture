using UnityEngine;

public class InGamePanelManager : MonoBehaviour
{
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject takedownPanel;
    [SerializeField] private GameObject inGameUIPanel;
    void Start()
    {
        losePanel.SetActive(false);
        takedownPanel.SetActive(false);
        inGameUIPanel.SetActive(true);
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
    }

    public void CloseLosePanel()
    {
        losePanel.SetActive(false);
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
