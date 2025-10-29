using System;
using UnityEngine;
using UnityEngine.Serialization;

public class DoorTrigger : MonoBehaviour
{
    [SerializeField] private SO_QuestGoal quest;
    [SerializeField] private SO_Mail mail;
    private bool _doorCanTrigger = true;


    private void Start()
    {
        MailManager.Instance.StartQuest(mail);
    }

    private void OnTriggerEnter(Collider other)
    { 
        if (other.gameObject.CompareTag("Player") && _doorCanTrigger) 
        { 
            quest.CurrentAmountAdd(); 
            quest.Evaluate();
            mail.CompletionCheck();
            _doorCanTrigger = false;
        }   
    }
}
