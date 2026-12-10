using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Goods", menuName = "Custom/Shop/Create Warehouse")]
public class ShopDB : ScriptableObject
{
    public GoodsData[] goods;
}
