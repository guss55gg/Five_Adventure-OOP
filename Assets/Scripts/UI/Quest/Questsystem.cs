using System.Collections;
using System.Collections.Generic;
using UnityEngine;
                                                   //อยู่ภายใต้ custom มันจะได้ไม่กระจายมาก เมนูจะเยอะ
[CreateAssetMenu(fileName = "New Quest", menuName = "Custom/QuestSystem/Create new quest")]
public class Questsystem : ScriptableObject
{
    
    [Header("Quest Data")]
    public string questName;
    public string questDiscription;
    public Objectives[] objectives;

    [Header("Reward")]
    public int goldReward;
    public float expReward;
    public int dimondReward;
    public int crystalReward;

    public List<ItemData> ItemReward;


}
