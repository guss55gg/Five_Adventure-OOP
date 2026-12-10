using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enermy 
{
    public int ide;
    public int atkpowere;
    public int speede;
    public int hpe;
    public int atkspeede;

    public int rewardScore = 1;
    public Enermy()
    {

    }

    public Enermy(int Id, int Speed, int Hp, int AtkSpeed, int AtkPower,int score = 1)
    {
        ide = Id;
        atkpowere = AtkPower;
        speede = Speed;
        atkspeede = AtkSpeed;
        hpe = Hp;
        rewardScore = score;
    }
}
