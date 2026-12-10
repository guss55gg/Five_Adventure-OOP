using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiveQuest : MonoBehaviour
{
    public Questsystem Quest;
    
    public void Clickquest()
    {
        QuestManager.Instance.AcceptQuest(Quest);
    }
}
