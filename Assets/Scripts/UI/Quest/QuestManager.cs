using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Objectives;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;
    public QuestTracker[] OngoingQuest;
    public Questsystem[] quests;
    public Dictionary<int, int> winCounter;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);

        OngoingQuest = new QuestTracker[3];

        //                          ด่าน  จำนวนที่ชนะ
        winCounter = new Dictionary<int, int>();
    }

    public void AcceptQuest(Questsystem Quest)
    {
        foreach (QuestTracker tracker in OngoingQuest)
        {
            if(tracker.trackedQuest == null)
            {
                continue;
            }
            if(tracker.trackedQuest == Quest)
            {
                Debug.Log("You already accepted quest");
                return;
            }
        }

        bool isFull = true;
        for (int  i = 0; i < OngoingQuest.Length; i++)
        {
            if (OngoingQuest[i].trackedQuest == null)
            {
                OngoingQuest[i] = new QuestTracker(Quest);
                isFull = false;

                //Update ui

                break;
            }
        }

        if (isFull)
        {
            Debug.Log("Cannot accepted more quest");
        }
        else
        {
            Debug.Log("The quest \"" + Quest.questName + "\" has been accepted");
        }

    }

    public void CancelQuest(int index)
    {
        if (OngoingQuest[index].trackedQuest != null)
        {
            Debug.Log("The quest \"" + OngoingQuest[index].questName + "\" has been accepted");
            OngoingQuest[index].trackedQuest = null;
        }
    }

    public void CompleteQuest(int index)
    {
        if(OngoingQuest[index].trackedQuest != null)
        {
            string itemlist = "";
            if(OngoingQuest[index].trackedQuest.ItemReward.Count > 0)
            {
                foreach (ItemData item in OngoingQuest[index].trackedQuest.ItemReward)
                {
                    if (item == null) continue;

                    itemlist = "Item reward :" + item.itemName + "\n";
                }
            }

         
        }
    }

    public void UpdateQuestProgress(ObjectiveType type , ScriptableObject targetData)
    {
        if (OngoingQuest == null)
            return;

        for (int i = 0; i < OngoingQuest.Length; i++)
        {
            if (OngoingQuest[i].trackedQuest != null)
            {
                OngoingQuest[i].UpdateProgressQuest(type, targetData);
                //Update Ui
            }
        }

        
    }


    public void Win()
    {
        var sceneLevel = PlayerPrefs.GetInt("Unlock");
        if (winCounter.ContainsKey(sceneLevel))
        {
            //                       บวกค่าก่อนเข้าฟังก์ชั่นก้จะได้วินปัจจุบันไปด้วย
          QuestWinCount(sceneLevel, ++winCounter[sceneLevel]);
        }
        else
        {      
            winCounter.Add(sceneLevel, 1);
            QuestUnlock(sceneLevel);
        }
    }

    private void QuestUnlock(int level)
    {
        for (int i = 0; i < quests.Length; i++)
        {
            if (quests[i].objectives[0].requiredAmount == level)
            {
               //Unlock logic
               break;
            }
        }
    }

    private void QuestWinCount(int level,int winCount)
    {
        for (int i = 0; i < quests.Length; i++)
        {
            /*
            if (quests[i].level == level)
            {
                if (winCount >= quests[i].objectives[0].requiredAmount)
                {
                    QuestWinCountComplete();
                }
                break;
            }
            */
            
        }
    }

    public void Lose()
    {

    }
}
