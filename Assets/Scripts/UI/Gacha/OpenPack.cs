using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenPack : MonoBehaviour
{
    [Header("Local Database")]
    [SerializeField] private HeroTable heroDB;

    [ContextMenu("OpenTest")]
    public void OpenTest()
    {
        var gachaItem = GachaSystem.Instance.GetRandomGachaItem();
        if(Inventorys.Instance != null)
        {
            Inventorys.Instance.AddItem(heroDB.GetHeroByID(gachaItem.ItemID));
        }
    }

    [ContextMenu("OpenTest1")]
    public void OpenTest1()
    {
        var gachaItem = GachaSystem.Instance.RandomMultiple(1);

    }

    [ContextMenu("OpenTest10")]
    public void OpenTest10()
    {
        var gachaItem = GachaSystem.Instance.RandomMultiple(10);
    }

    [SerializeField] private int cardPrice = 5;


    //ตรวจกระเป๋าก่อนซื้อ ป้องกันเงินติดลบ
    private bool CheckBalance(int cost)
    {
        var currentBalance = DBManager.gold;
        if (currentBalance - cost < 0) return false; //เงินลบด้วยค่าใช้จ่ายแล้วติดลบ ไม่ผ่าน
        return true;
    }

    public void Random(int amount)
    {
        var totalPrice = cardPrice * amount; //คำนวณราคาที่ต้องจ่าย
        if (CheckBalance(totalPrice) == false) return; //ไม่ผ่าน เงินไม่พอ
        DBManager.gold -= totalPrice; //ตัดเงินในกระเป๋า
        var items =  GachaSystem.Instance.RandomMultiple(amount);
        if (Inventorys.Instance != null)
        {
            for (int i = 0; i < items.Length; i++)
            {
                Inventorys.Instance.AddItem(heroDB.GetHeroByID(items[i].ItemID));
            }
        }
    }
}
