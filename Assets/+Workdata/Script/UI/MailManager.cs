using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MailManager : MonoBehaviour
{
    [SerializeField] private Button mailButton;
    [SerializeField] private GameObject mailPanel;
    [SerializeField] private GameObject newMailSignal;
    private void Start()
    {
        mailPanel.SetActive(false);
        newMailSignal.SetActive(false);
        mailButton.onClick.AddListener(OnPressMailButton);
    }
    
    private void OnPressMailButton()
    {
        if (mailPanel.activeInHierarchy == false)
        {
            mailPanel.SetActive(true);
            newMailSignal.SetActive(false);
        }
        else if (mailPanel.activeInHierarchy)
        {
            mailPanel.SetActive(false);
        }
    }
    
    //Quest System

    public static MailManager Instance { get; private set; }

    public List<SO_Mail> allQuests = new List<SO_Mail>();
    private int currentQuest = 1;
    
    private List<SO_Mail> activeQuests = new List<SO_Mail>();
    private List<SO_Mail> completedQuests = new List<SO_Mail>();

    // Unity Events for other scripts to subscribe to
    public UnityEvent<SO_Mail> OnQuestStarted;
    public UnityEvent<SO_Mail> OnQuestCompleted;
    
    [SerializeField]private TMP_Text questNameText;
    [SerializeField]private TMP_Text descriptionText;
    
    [SerializeField]private Win wincondition;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        //activeQuests.Add (allQuests[0]);
        StartQuest(allQuests[0]);
    }

    public void StartQuest(SO_Mail quest)
    {
        if (!activeQuests.Contains(quest))
        {
            activeQuests.Add(quest);
            quest.Initialize();
            OnQuestStarted?.Invoke(quest);
            questNameText.text = "";
            questNameText.text += quest.questName;
            descriptionText.text = "";
            descriptionText.text = quest.description;
        }
    }
    

    public void CompleteQuest(SO_Mail quest)
    {
        wincondition.WinPlus();
        if (activeQuests.Contains(quest))
        {
            activeQuests.Remove(quest);
            completedQuests.Add(quest);
            OnQuestCompleted?.Invoke(quest);
            //activeQuests.Add (allQuests[0 + currentQuest]);
            StartQuest(allQuests[0 + currentQuest]);
            currentQuest++;
        }
    }

    public void _newMailSignalActive()
    {
        newMailSignal.SetActive(true);
    }
}
