using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ThisCardhero : MonoBehaviour
{
    public List<Card> thisCard = new List<Card>();
    List<int> listhero = new List<int>() {};
    public int id;

    public Sprite thisSprite;
    public Image thatImagehero;

    void Start()
    {
        thisCard.Add(CardDataBase.cardlist[id]);
        id = thisCard[0].id;
        thisSprite = thisCard[0].thatImagehero;

        thatImagehero.sprite = thisSprite;
    }
    void Update()
    {
    }
}
