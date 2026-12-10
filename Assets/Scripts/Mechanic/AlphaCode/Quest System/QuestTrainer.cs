using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Alpha
{
    public class QuestTrainer : MonoBehaviour
    {
        public int debugLevel;
        public QuestData[] debugQuests;

        [ContextMenu("Win")]
        public void CompleteLevel()
        {
            QuestManager.Instance.LevelComplete(debugLevel);
        }

        [ContextMenu("Accept")]
        public void AcceptQuest()
        {
            for (int i = 0; i < debugQuests.Length; i++)
            {
                QuestManager.Instance.AcceptQuest(debugQuests[i]);
            }
        }
    }
}
