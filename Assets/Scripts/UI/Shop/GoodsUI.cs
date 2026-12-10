using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class GoodsUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private TextMeshProUGUI pricetag;
    [SerializeField] private TextMeshProUGUI Quantitytag;
    [SerializeField] private Image priceIcon;
    [SerializeField] private Button buyBtn;

    private const string prefixPrice = "Price: ";
    private const string QuantityValue = "Quantity: ";
    [SerializeField] private Sprite[] priceTypes;

    private void SetIcon(Sprite sprite)
    {
        icon.sprite = sprite;
    }

    private void SetPrice(float price)
    {
        pricetag.text = prefixPrice + price.ToString("F0");
    }

    private void SetLabel(string name)
    {
        label.text = name;
    }

    private void SetPriceIcon(Sprite icon)
    {
        priceIcon.sprite = icon;
    }

    private void SetQuantity(float quantity)
    {
        Quantitytag.text = QuantityValue + quantity.ToString();
    }

    public void AssignInfo(GoodsData info)
    {
        SetIcon(info.goodsIcon);
        SetPrice(info.price);
        SetLabel(info.goodsName);
        SetQuantity(info.Quantity);
        switch (info.priceType)
        {
            case GoodsData.CurrencyType.Gold:
                SetPriceIcon(priceTypes[0]);
                break;
            case GoodsData.CurrencyType.Diamond:
                SetPriceIcon(priceTypes[1]);
                break;
            case GoodsData.CurrencyType.Crystal:
                SetPriceIcon(priceTypes[2]);
                break;
            case GoodsData.CurrencyType.Star:
                SetPriceIcon(priceTypes[3]);
                break;
            default:
                break;
        }
    }

    public void AddListener(Action callback)
    {
        buyBtn.onClick.AddListener(() => callback());
    }
}
