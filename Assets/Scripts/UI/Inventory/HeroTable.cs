using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Hero Table", menuName = "Custom/Data/Create HeroTable")]
public class HeroTable : ScriptableObject
{
    [SerializeField] private HeroData[] heroes; //Serialize ใส่เองใน Inspector เท่านั้น โค้ดจะได้แก้ไม่ได้หรือเผลอไปแก้

    //Run-time data
    private Dictionary<int, HeroData> tableCache;
    private Dictionary<int, HeroData> Table
    {
        get
        {
            if (tableCache == null)
            {
                tableCache = new Dictionary<int, HeroData>();
                for (int i = 0; i < heroes.Length; i++)
                {
                    var item = heroes[i];
                    tableCache.Add(item.HeroId, item);
                }
            }
            return tableCache;
        }
    }

    public HeroData GetHero(int index) //เข้าถึงแบบตามลำดับ Array
    {
        return heroes[index];
    }

    public HeroData[] GetAllHero()
    {
        return heroes;
    }

    public HeroData GetHeroByID(int id) //เข้าถึงแบบตามไอดี
    {
        if (Table.TryGetValue(id, out var result)) //เช็คก่อนคืนค่า ป้องกันไอดีนอกกลุ่ม 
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