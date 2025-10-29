using UnityEngine;

[CreateAssetMenu(fileName = "QuestGoal", menuName = "Scriptable Objects/QuestGoal")]
public class SO_QuestGoal : ScriptableObject
{
    public string goalDescription;
    public int currentAmount;
    public int requiredAmount;
    public bool isCompleted;

    public virtual void InitializeGoal()
    {
        currentAmount = 0;
        isCompleted = false;
    }

    public void CurrentAmountAdd()
    {
        currentAmount += 1;
    }

    public void Evaluate()
    {
        if (currentAmount >= requiredAmount)
        {
            isCompleted = true;
        }
    }
}
