using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Objectives
{
    public ObjectiveType type;
    public ScriptableObject targetDetail;
    public int requiredAmount = 0;

    [Tooltip("เลเวลของด่าน")]
    public int Level = 0;

    public int currentAmount = 0;
    public bool isCompleted = false;

    public Objectives(Objectives objective) //ctrl+r เปลี่ยนชื่อ
    {
        Level = objective.Level;
        type = objective.type;
        targetDetail = objective.targetDetail;
        requiredAmount = objective.requiredAmount;
        currentAmount = objective.currentAmount;
        isCompleted = objective.isCompleted;
    }

    public enum ObjectiveType
    {
        Play,
        Unlock
    }

}

