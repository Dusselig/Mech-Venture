using System.Collections.Generic;
using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "Mail", menuName = "Scriptable Objects/Mail")]
public class SO_Mail : ScriptableObject
{
    public string questName;
    [TextArea] public string description;
    public List<SO_QuestGoal> goals;
    
    
    
    public void Initialize()
    {
        foreach (var goal in goals)
        {
            goal.InitializeGoal();
        }
    }

    public void CompletionCheck()
    {
        // Check if goals are complete
        bool allGoalsComplete = true;
        foreach (var goal in goals)
        {
            if (!goal.isCompleted)
            {
                allGoalsComplete = false;
                break;
            }
        }

        if (allGoalsComplete)
        {
            MailManager.Instance._newMailSignalActive();
            MailManager.Instance.CompleteQuest(this);
        }
    }
}
