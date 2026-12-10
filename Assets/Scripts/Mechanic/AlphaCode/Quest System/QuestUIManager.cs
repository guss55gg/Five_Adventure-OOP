using System.Collections.Generic;
using UnityEngine;

namespace Alpha
{
    public class QuestUIManager : PersistentSingleton<QuestUIManager>
    {
        [SerializeField] private QuestbarUI prefabmain;
        [SerializeField] private QuestbarUI prefabspecial;
        [SerializeField] private Transform mainContainer;
        [SerializeField] private Transform specialContainer;
        [SerializeField] private bool loadUI;
        private List<QuestbarUI> spawnedQuest; //ค้นคว้า List

        private void Start()
        {
            spawnedQuest = new List<QuestbarUI>();
            if (loadUI) UpdateQuest();
        }

        private void ClearQuest()
        {
            for (int i = 0; i < spawnedQuest.Count; i++)
            {
                if (spawnedQuest[i] == null) continue;
                Destroy(spawnedQuest[i].gameObject);
            }
        }

        [ContextMenu("Debug Update")]
        public void UpdateQuest()
        {
            ClearQuest();
            var info = QuestManager.Instance.GetQuests();
            foreach (var quest in info)
            {
                CreateBar(quest, null);
            }
        }

        public void CreateBar(QuestData data, QuestTracker tracker)
        {
            var go = Instantiate(prefabmain, mainContainer);
            go.SetData(data);
            spawnedQuest.Add(go);

        }
    }
}
