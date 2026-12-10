using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Alpha
{
    [CreateAssetMenu(fileName = "Quest", menuName = "Custom/Quest/Create Quest(v2)")]
    public class QuestData : ScriptableObject
    {
        public int questId;
        public string questName;
        [TextArea]
        public string questDesc;

        [SerializeField] private QuestType m_type;
        public QuestType questType => m_type;

        public int targetLevel;
        [Header("Count Only")]
        public int targetAmount;

        public QuestRewardData reward;
    }

    public enum QuestType
    {
        /// <summary>
        /// No assign
        /// </summary>
        Undefine,
        /// <summary>
        /// Victory count
        /// </summary>
        Counting,
        /// <summary>
        /// win and reach certain level
        /// </summary>
        Reaching,
    }

    public class QuestTracker
    {
        public QuestData quest;
        public QuestProgress progress;
        public bool IsClaimed;
        public event System.Action<QuestData> OnCompleted;

        public QuestTracker()
        {
        }

        public QuestTracker(QuestData quest)
        {
            this.quest = quest;
            IsClaimed = false;
        }

        public void Clean()
        {
            quest = null;
            progress = default;
            OnCompleted = null; //ล้างevent
        }

        public void Progress(int id, QuestProgress prog)
        {
            if (quest.questId != id) return;
            switch (quest.questType)
            {
                case QuestType.Counting:
                    progress.amount += prog.amount;
                    Debug.Log($"{quest.questName}({quest.questId}) has progress increased ({progress.amount})");
                    if(progress.amount >= quest.targetAmount)
                    {
                        progress.complete = true;
                        OnCompleted?.Invoke(quest);
                        Debug.Log($"{quest.questName} has completed!");
                    }
                    break;
                case QuestType.Reaching:
                    progress = prog;
                    Debug.Log($"{quest.questName}({quest.questId}) has reach level");
                    if (progress.complete)
                    {
                        OnCompleted?.Invoke(quest);
                    }
                    break;
                default:
                    break;
            }
        }

        public int GetId()
        {
            return quest.questId;
        }

        public int GetLevel()
        {
            return quest.targetLevel;
        }

        public QuestType GetQuestType()
        {
            return quest.questType;
        }
    }

    //ขี้เกียจเขียนฟังก์ชั่นส่งทีละค่า ผมเลยเขียนโครง struct ไว้จุข้อมูลเป็นก้อนแล้วเลือกส่งเอา
    public struct QuestProgress
    {
        public int amount;
        public float progress;
        public bool complete;
    }
}
