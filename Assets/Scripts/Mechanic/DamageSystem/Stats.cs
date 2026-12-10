using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Stats
{
    public int Attack;
    public float AttackSpeed; //ให้คำนิยามเป็น AttackSpeed 1 เท่ากับตีหนึ่งทีต่อหนึ่งวินาที ปล.อันนี้คือแล้วแต่จะตีความให้การทำงาน
    public float Speed;
    public bool Dead;

    public Stats(Card info)
    {
        Attack = info.atkpower;
        AttackSpeed = info.atkspeed;
        Speed = info.speed;
        Dead = false;       
    }

    public Stats(Enermy info)
    {
        Attack = info.atkpowere;
        AttackSpeed = info.atkspeede;
        Speed = info.speede;
        Dead = false;
    }
    
    public Stats(HeroData.Status info)
    {
        Attack = info.AttackPower;
        AttackSpeed = info.AttackSpeed;
        Speed = info.Speed;
        Dead = false;
    }
}
