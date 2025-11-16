using UnityEngine;

public class KillTrigger : MonoBehaviour
{
    [SerializeField]private SO_QuestGoal questGoal;
    [SerializeField]private SO_Mail mail;
    [SerializeField]private bool _triggerActive;

    private void Start()
    {
        _triggerActive = true;
    }
    public void DestroyedGameObject()
    {
        if (_triggerActive)
        {
            Debug.Log("DestroyedGameObject");
            questGoal.CurrentAmountAdd();
            questGoal.Evaluate();
            mail.CompletionCheck();
            _triggerActive = false;
        }
    }
}
