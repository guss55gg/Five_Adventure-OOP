using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Gacha Table", menuName = "Custom/Gacha/Create Table")]
public class GachaTable : ScriptableObject
{
    //                                 v Array เข้าแบบ a[0] a[1] 
    [SerializeField] private GachaItem[] items; //Serialize ใส่เองใน Inspector เท่านั้น โค้ดจะได้แก้ไม่ได้หรือเผลอไปแก้

    //Run-time data
    // dictionary ก็เข้าแบบ " key  , value "  a[0] a["5555"]
    private Dictionary<string, object> test;
    private Dictionary<int, GachaItem> tableCache;
    private Dictionary<int, GachaItem> Table
    {
        get
        {
            if(tableCache == null)
            {
                tableCache = new Dictionary<int, GachaItem>();
                for (int i = 0; i < items.Length; i++)
                {
                    var item = items[i];
                    tableCache.Add(item.ItemID, item);
                }
            }
            return tableCache;
        }
    }

    public GachaItem GetItem(int index) //เข้าถึงแบบตามลำดับ Array
    {
        var value = test["dasdq"];
        return items[index];
    }

    public GachaItem[] GetAllItem()
    {
        return items;
    }

    public GachaItem GetItemByID(int id) //เข้าถึงแบบตามไอดี
    {
        if(Table.TryGetValue(id, out var result)) //เช็คก่อนคืนค่า ป้องกันไอดีนอกกลุ่ม 
        {
            return result;
        }
        else
        {
            Debug.LogWarning($"Item ID({id}) is not found!");
            return null;
        }
    }
}