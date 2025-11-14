using UnityEngine;

public class Win : MonoBehaviour
{
    [SerializeField] private int winCondition;
    [SerializeField]private int winConditionCount;
    [SerializeField]private InGamePanelManager inGamePanelManager;
    public void WinPlus()
    {
        winConditionCount++;
        if (winConditionCount >= winCondition)
        {
            inGamePanelManager.OpenWinPanel();
        }
    }
}
