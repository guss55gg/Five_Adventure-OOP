using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Goods" , menuName = "Custom/Shop/Create Goods")]
public class GoodsData : ScriptableObject
{
    public enum CurrencyType
    {
        Gold,
        Diamond,
        Crystal,
        Star
    }

    public string goodsName;
    public CurrencyType priceType;
    public int price;
    public int Quantity;
    public Sprite goodsIcon; //รูปปกสินค้า

    [Header("Character")]
    public HeroData hero;
    public int heroAmount;

    [Header("Currency")]
    public CurrencyType currencyType;
    public int currencyAmount;

    [Header("Items")]
    public ItemData item;
    public int itemAmount;
}
