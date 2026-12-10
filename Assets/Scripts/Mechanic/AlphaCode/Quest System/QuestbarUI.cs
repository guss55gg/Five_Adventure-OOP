using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Alpha
{
    public class QuestbarUI : MonoBehaviour
    {
        [SerializeField] private Button acceptBtn; //เฉพาะสถานะ Not accept
        [SerializeField] private Button cancelBtn; //เฉพาะสถานะ Accepted
        [SerializeField] private Button claimBtn; //เฉพาะสถานะ Completed
        [SerializeField] private TMPro.TextMeshProUGUI title;
        private Button lastAct;
        private QuestData quest;
        /// <summary>
        /// สิ่งที่จะเกิดเหมือนกดปุ่ม (แบบสั่งผ่านโค้ดแบบกำหนดเฉพาะ)
        /// </summary>
        /// <param name="callback"></param>
        private void AddListener(Action callback)
        {

        }


        //public ทั้ง 3 Add มันจะดูแปลกๆ พอไม่มีคลาสอื่นใช้มันก็ควรเป็น private แต่ก็ดูก่อนว่าอนาคตคลาสอื่นจะใช้ไหม
        public void AddAcceptListener(Action callback)
        {
            acceptBtn.onClick.AddListener(() => callback());
        }

        public void AddCancelListener(Action callback)
        {
            cancelBtn.onClick.AddListener(() => callback());
        }

        public void AddClaimListener(Action callback)
        {
            claimBtn.onClick.AddListener(() => callback());
        }

        public void SetData(QuestData data)
        {
            title.text = data.questName;
            quest = data;
            QuestStatus currentStatus;
            if (QuestManager.Instance.HasQuest(quest))
            {
                QuestManager.Instance.CheckExistQuest(data);

                if (QuestManager.Instance.HasComplete(quest))
                {
                    if (QuestManager.Instance.IsClaimable(quest))
                    {
                        print("Claim able");
                        currentStatus = QuestStatus.Claimable;
                    }
                    else
                    {
                        print("Claimed");
                        currentStatus = QuestStatus.Claimed;
                    }
                }
                else
                {
                    print("Accept");
                    currentStatus = QuestStatus.Accepted;
                }
            }
            else
            {
                print("not accept");
                currentStatus = QuestStatus.NotAccept;
            }
            AddAcceptListener(delegate {
                if (QuestManager.Instance.AcceptQuest(quest))
                {
                    UpdateStatus(QuestStatus.Accepted);
                }
            });
            AddCancelListener(delegate
            {
                if (QuestManager.Instance.HasQuest(quest) == false) return; //ป้องกันยกเลิกเควสที่ยังไม่ได้รับ
                if (QuestManager.Instance.HasComplete(quest) == true) return; //ป้องกันเควสที่เสร็จไปแล้ว ไม่ให้ยกเลิก
                UpdateStatus(QuestStatus.NotAccept);
                QuestManager.Instance.RemoveQuest(quest);
            });
            AddClaimListener(delegate
            {
                if (QuestManager.Instance.HasComplete(quest) == false) return; //ป้องกันเคลมเควสทั้งที่ยังไม่เสร็จ
                var txt = claimBtn.GetComponentInChildren<TextMeshProUGUI>();
                txt.text = "Claimed";
                claimBtn.interactable = false;
                UpdateStatus(QuestStatus.Claimed);
                QuestManager.Instance.ClaimReward(quest);

            });
            UpdateStatus(currentStatus);
        }

        public enum QuestStatus
        {
            NotAccept,
            Accepted,
            Claimable,
            Claimed
        }

        public void UpdateStatus(QuestStatus status)
        {
            Button act = null;
            switch (status)
            {
                case QuestStatus.NotAccept:
                    act = acceptBtn;
                    break;
                case QuestStatus.Accepted:
                    act = cancelBtn;
                    break;
                case QuestStatus.Claimable:
                    act = claimBtn;
                    break;
                case QuestStatus.Claimed:
                    act = claimBtn;
                    var txt = claimBtn.GetComponentInChildren<TextMeshProUGUI>();
                    txt.text = "Claimed";
                    claimBtn.interactable = false;
                    break;
                default:
                    break;
            }
            if(lastAct != null)
            {
                lastAct.gameObject.SetActive(false);
            }
            if(act != null) act.gameObject.SetActive(true);
            lastAct = act;
        }
    }
}
