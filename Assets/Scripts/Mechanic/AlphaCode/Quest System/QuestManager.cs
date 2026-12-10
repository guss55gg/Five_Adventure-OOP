using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

namespace Alpha
{
    public class QuestManager : PersistentSingleton<QuestManager>
    {
        [Header("Quest Database")]
        [SerializeField] private QuestData[] quests;

        [Header("Quest Progression")]
        private Dictionary<int, QuestTracker> progressDicts; //ค้นคว้า Dictionary
        public event System.Action<int, QuestProgress> OnUpdateProgress; //ค้นคว้า Event driven

        protected override void Awake()
        {
            base.Awake();
            progressDicts = new Dictionary<int, QuestTracker>();
        }

        public QuestData[] GetQuests()
        {
            return quests;
        }

        public void LevelComplete(int level)
        {
            bool foundQuest = false;
            foreach (var item in progressDicts)
            {
                var questId = item.Value.GetId();
                switch (item.Value.GetQuestType())
                {
                    case QuestType.Counting: //Increment
                        if (item.Value.GetLevel() == level)
                        {
                            OnUpdateProgress?.Invoke(questId, new QuestProgress { amount = 1 });
                            foundQuest = true;
                        }
                        break;
                    case QuestType.Reaching: //Set Level
                        print("Reach level");
                        if (level >= item.Value.GetLevel())
                        {
                            print("Completeeee");
                            OnUpdateProgress?.Invoke(questId, new QuestProgress { complete = true });
                            foundQuest = true;
                        }
                        break;
                    default:
                        break;
                }
            }
            if (!foundQuest)
            {
                Debug.Log("Quest not found!");
            }
        }

        public void CheckQuest(QuestData quest,QuestTracker tracker)
        {
            //เช็คเควสหากเป็นประเภทปลดด่าน
            switch (quest.questType)
            {
                case QuestType.Reaching:
                    print("This quest is reach (CQ)");
                    int currentLevel = PlayerPrefs.GetInt("Unlock");
                    if (currentLevel >= quest.targetLevel)
                    {
                        print("it has been complete");
                        tracker.Progress(quest.questId, new QuestProgress { complete = true });
                    }
                    QuestUIManager.Instance.UpdateQuest(); //Need to update ui
                    print("Complete Instant after found");
                    break;
                default:
                    break;
            }
        }

        public void CheckExistQuest(QuestData quest)
        {
            var tracker = progressDicts[quest.questId];
            //เช็คเควสหากเป็นประเภทปลดด่าน
            switch (quest.questType)
            {
                case QuestType.Reaching:
                    print("This quest is reach (CEQ)");
                    int currentLevel = PlayerPrefs.GetInt("Unlock");
                    if (currentLevel >= quest.targetLevel)
                    {
                        print("it has been complete");
                        tracker.Progress(quest.questId, new QuestProgress { complete = true });
                    }
                    print("Complete Instant after found");
                    break;
                default:
                    break;
            }
        }

        public bool AcceptQuest(QuestData quest)
        {
            if(progressDicts.ContainsKey(quest.questId))
            {
                Debug.Log("Quest is already accepted!");
                return false; //คืนสถานะจะได้เช็คได้
            }
            var tracker = new QuestTracker(quest);
            OnUpdateProgress += tracker.Progress;
            progressDicts.Add(quest.questId, tracker);

            CheckQuest(quest, tracker);

            Debug.Log($"Quest: {quest.questName} has Accept!");
            return true;
        }

        public bool RemoveQuest(QuestData quest)
        {
            if (HasQuest(quest) == false) return false;

            //ล้างค่าและลบทิ้ง อาจจะป้องกันเรื่อง Garbage collection
            OnUpdateProgress -= progressDicts[quest.questId].Progress; //จำเป็นต้องลบฟังก์ชั่นออกจาก Event
            progressDicts[quest.questId].Clean();
            progressDicts[quest.questId] = null;

            progressDicts.Remove(quest.questId);
            Debug.Log($"Quest: {quest.questName} has Remove!");
            return true;
        }

        public void ClaimReward(QuestData quest)
        {
            progressDicts[quest.questId].IsClaimed = true;
            GiveReward(quest);
        }

        public bool HasQuest(QuestData quest)
        {
            return progressDicts.ContainsKey(quest.questId);
        }

        public bool HasComplete(QuestData quest)
        {
            if (HasQuest(quest))
            {
                return progressDicts[quest.questId].progress.complete;
            }
            else
            {
                return false;
            }
        }

        public bool IsClaimable(QuestData quest)
        {
            return !progressDicts[quest.questId].IsClaimed;
        }

        private void GiveReward(QuestData quest)
        {
            var reward = quest.reward;
            switch (reward.currencyType)
            {
                case GoodsData.CurrencyType.Gold:
                    DBManager.gold += reward.currencyAmount;
                    break;
                case GoodsData.CurrencyType.Diamond:
                    DBManager.dimond += reward.currencyAmount;
                    break;
                case GoodsData.CurrencyType.Crystal:
                    DBManager.crystal += reward.currencyAmount;
                    break;
                default:
                    break;
            }
        }
    }
}
