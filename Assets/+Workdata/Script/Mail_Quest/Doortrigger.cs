using UnityEngine;

public class Doortrigger : MonoBehaviour
{
    [SerializeField]private SO_QuestGoal questGoal;
    [SerializeField]private SO_Mail mail;
    [SerializeField]private bool _triggerActive;
    
    private void Start()
    {
        _triggerActive = true;
        
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player"&& _triggerActive)
        {
            questGoal.CurrentAmountAdd();
            questGoal.Evaluate();
            mail.CompletionCheck();
            _triggerActive = false;
        }
    }
}
