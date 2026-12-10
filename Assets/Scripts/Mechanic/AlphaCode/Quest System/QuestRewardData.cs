using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Alpha
{
    [CreateAssetMenu(fileName = "Quest", menuName = "Custom/Quest/Create QuestReward(v2)")]
    public class QuestRewardData : ScriptableObject
    {
        [Header("Reward Unlock")]
        public int[] unlockIds;

        [Header("Reward Items")]
        public ItemStack[] stacks;

        [Header("Reward Money")]
        public GoodsData.CurrencyType currencyType;
        public int currencyAmount;
    }

    [System.Serializable]
    public struct ItemStack
    {
        public ItemData item;
        public int amount;
    }
}
