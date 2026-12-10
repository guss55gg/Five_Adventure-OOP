using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private GoodsUI prefab;

    [Header("Warehouse")]
    [SerializeField] private ShopDB warehouse_character;
    [SerializeField] private ShopDB warehouse_currency;

    private struct PriceInfo
    {
        public GoodsData.CurrencyType Type;
        public int Price;

        public PriceInfo(GoodsData data)
        {
            Type = data.priceType;
            Price = data.price;
        }
    }

    private void Start()
    {
        AddGoods_W1();
        AddGoods_W2();
    }

    private void AddGoods_W1()
    {
        GoodsData[] goods = warehouse_character.goods;
        for (int i = 0; i < goods.Length; i++)
        {
            var go = CreateUI(goods[i]);
            var data = goods[i];
            go.AddListener(() => Payment(new PriceInfo(data), delegate { AddCharacter(data.hero); }));
        }
    }
    private void AddGoods_W2()
    {
        GoodsData[] goods = warehouse_currency.goods;
        for (int i = 0; i < goods.Length; i++)
        {
            var go = CreateUI(goods[i]);
            var data = goods[i];
            go.AddListener(() => Payment(new PriceInfo(data), delegate { AddResource(data.currencyType, data.currencyAmount); }));
        }
    }

    private GoodsUI CreateUI(GoodsData data)
    {
        var go = Instantiate(prefab, container);
        go.AssignInfo(data);
        return go;
    }

    private void AddCharacter(HeroData hero)
    {
        Inventorys.Instance.AddItem(hero);
    }

    private void AddResource(GoodsData.CurrencyType type,int value)
    {
        switch (type)
        {
            case GoodsData.CurrencyType.Gold:
                DBManager.gold += value;
                break;
            case GoodsData.CurrencyType.Diamond:
                DBManager.dimond += value;
                break;
            case GoodsData.CurrencyType.Crystal:
                DBManager.crystal += value;
                break;
            case GoodsData.CurrencyType.Star:
                DBManager.star += value;
                break;
            default:
                break;
        }
    }

    private bool Payment(PriceInfo info,Action transcation)
    {
        switch (info.Type)
        {
            case GoodsData.CurrencyType.Gold:
                if (DBManager.gold - info.Price < 0) return false;
                DBManager.gold -= info.Price;
                break;
            case GoodsData.CurrencyType.Diamond:
                if (DBManager.dimond - info.Price < 0) return false;
                DBManager.dimond -= info.Price;
                break;
            case GoodsData.CurrencyType.Crystal:
                if (DBManager.crystal - info.Price < 0) return false;
                DBManager.crystal -= info.Price;
                break;
            case GoodsData.CurrencyType.Star:
                if (DBManager.star - info.Price < 0) return false;
                DBManager.star -= info.Price;
                break;
            default:
                return false;
        }
        transcation();
        return true;
    }
}
