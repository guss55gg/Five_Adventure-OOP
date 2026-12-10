using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ThisCard : MonoBehaviour
{
    public List<Card> thisCard = new List<Card>();
    List<int> listhero = new List<int>() { 0, 1, 4 };
    public int ID; //ID ที่เรากำหนด เช่้น 1001 1235 2358
    public int Index; //ลำดับ Array 0 1 2 3 4 
    public static int cardId;

    public Sprite thisSprite;
    public Image thatImagehero;

    private enum Mode
    {
        Origin,
        Managed
    }
    [SerializeField] private Mode mode = Mode.Origin;

    void Start()
    {
        switch (mode)
        {
            case Mode.Origin:
                RandomFromFixedDB();
                break;
            case Mode.Managed:
                break;
            default:
                break;
        }
    }
    #region Gameplay
    private void RandomFromFixedDB()
    {
        int heroidlist = Random.Range(0, listhero.Count);
        Index = heroidlist; //ใช้แค่อันนี้นิ
        cardId = Index; //ไม่เคยถูกใช้

        thisCard.Add(CardDataBase.cardlist[Index]);
        ID = thisCard[0].id;
        thisSprite = thisCard[0].thatImagehero;
        SetIcon(thisSprite);
        //thatImagehero.sprite = thisSprite;
    }
    #endregion

    #region Inventory
    public HeroData heroCard;
    public void SetData(HeroData card)
    {
        ID = card.HeroId;
        thisSprite = card.icon;
        thatImagehero.sprite = card.icon;
        heroCard = card;
    }

    public void SetIcon(Sprite icon)
    {
        thatImagehero.sprite = icon;
    }
    #endregion
}
