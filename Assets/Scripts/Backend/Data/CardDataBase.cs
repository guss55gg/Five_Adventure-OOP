using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardDataBase : MonoBehaviour
{
    public static List<Card> cardlist = new List<Card>()
    {
        // 1 = Speed //2 = Hp //3 = AttackSpeed // 4 = AttacPower
                                               //1  2  3  4
        new Card(0, Resources.Load<Sprite>("1"), 1, 300, 3, 35),
        new Card(1, Resources.Load<Sprite>("2"), 2, 450, 2, 25),
        new Card(2, Resources.Load<Sprite>("3"), 5, 250, 1, 15),
        new Card(3, Resources.Load<Sprite>("4"), 3, 200, 4, 40),
        new Card(4, Resources.Load<Sprite>("5"), 2, 250, 3, 30),
        new Card(5, Resources.Load<Sprite>("6"), 2, 100, 5, 15),
    };
}
