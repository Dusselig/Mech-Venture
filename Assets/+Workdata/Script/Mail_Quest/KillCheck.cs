using TMPro;
using UnityEngine;

public class KillCheck : MonoBehaviour
{
    [SerializeField]private SO_QuestGoal questGoal;
    [SerializeField]private SO_Mail mail;
    [SerializeField]private GameObject enemyCheck;
    private bool _triggerActive;


    [SerializeField] private GameObject doorCollider;
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private AudioSource doorAudioSource;
    private void Start()
    {
        _triggerActive = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_triggerActive &&  !enemyCheck.activeSelf)
        {
            questGoal.CurrentAmountAdd();
            questGoal.Evaluate();
            mail.CompletionCheck();
            _triggerActive = false;
            
            doorCollider.SetActive(false);
            doorAnimator.enabled = true;
            doorAudioSource.Play();
        }
    }
}
