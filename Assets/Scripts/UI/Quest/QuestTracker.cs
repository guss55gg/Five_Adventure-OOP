using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Objectives;

[System.Serializable]
public class QuestTracker
{
    [Header("Quest Data")]
    public Questsystem trackedQuest;

    [Header("Quest Detials")]
    public string questName;
    public string questDescription;
    public Objectives[] objectives;
    public bool QuestcanComplate;

    public QuestTracker(Questsystem questData)
    {
        trackedQuest = questData;
        questDescription = questData.questDiscription;

        objectives = new Objectives[questData.objectives.Length];

        for (int i = 0; i < questData.objectives.Length; i++)
        {
            objectives[i] = new Objectives(questData.objectives[i]);
        }
    }
    public void UpdateProgressQuest(ObjectiveType type, ScriptableObject targetData)
    {
        if (objectives == null)
           return;

        foreach(Objectives objt in objectives)
        {
            if (objt.type == type)
            {
                if(objt.targetDetail == targetData)
                {
                    objt.currentAmount ++;
                    if(objt.currentAmount >= objt.requiredAmount)
                    {
                        objt.isCompleted = true;

                    }
                }
            }
        }
        
    }

    public void Checkcomplate()
    {
        bool allComplate = true;
        foreach (Objectives objt in objectives)
        {
            if (!objt.isCompleted)
            {
                allComplate = false;
                break;
            }
        }
        if (!allComplate)
        {
            QuestcanComplate = false;
            Debug.Log("Quest Complate");
        }
        else
        {
            QuestcanComplate = true;
        }
    }
}

