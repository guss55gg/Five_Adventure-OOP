using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnermyDataBase : MonoBehaviour
{
    public static List<Enermy> enermylist = new List<Enermy>()
    {
        // 1 = Speed //2 = Hp //3 = AttackSpeed // 4 = AttackPower
                    //1  2  3  4                      
        new Enermy(0, 1, 250, 3, 15),
        new Enermy(1 , 2, 300, 2, 13, 2),
        new Enermy(2, 1, 50, 1, 10),
        new Enermy(3, 3, 300, 4, 45),
        new Enermy(4, 2, 250, 3, 30),
        new Enermy(5, 2, 100, 5, 15),
    };
}
