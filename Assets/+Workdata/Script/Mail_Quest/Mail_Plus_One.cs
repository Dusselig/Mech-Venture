using UnityEngine;

namespace _Workdata.Script.Mail_Quest
{
    public class MailPlusOne : MonoBehaviour
    {
        [SerializeField]private SO_QuestGoal questGoal;
        [SerializeField]private SO_Mail mail;
        [SerializeField]private bool triggerActive;

        private void Start()
        {
            triggerActive = true;
        }
        public void AddOneToMailGoal()
        {
            if (triggerActive)
            {
                questGoal.CurrentAmountAdd();
                questGoal.Evaluate();
                mail.CompletionCheck();
                triggerActive = false;
            }
        }
    }
}
