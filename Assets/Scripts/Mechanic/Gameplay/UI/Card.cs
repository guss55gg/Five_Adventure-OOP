using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Card
{
    public int id;
    public int atkpower;
    public int speed;
    public int hp;
    public int atkspeed;
    public Sprite thatImagehero;
    public Card()
    {

    }

    public Card(int Id, Sprite ThatImagehero, int Speed, int Hp, int AtkSpeed, int AtkPower)
    {
        id = Id;
        atkpower = AtkPower;
        speed = Speed;
        atkspeed = AtkSpeed;
        hp = Hp;
        thatImagehero = ThatImagehero;
    }
}
