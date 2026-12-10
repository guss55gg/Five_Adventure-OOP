using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    //คลาสลอย เหมือน Inventory
    public static EquipmentManager Instance;

    //ระบบเลือกการ์ดเข้าทีม
    [SerializeField] private List<HeroData> team;
    public int TeamCount => team.Count;
    public HeroData[] Team => team.ToArray();

    [Header("Settings")]
    [SerializeField] private bool allowDuplicate; //อนุญาตตัวละครซ้ำ

    private void Awake()
    {
        Instance = this;
    }

    public HeroData[] GetData()
    {
        return team.ToArray();
    }

    public HeroData GetAtIndex(int index)
    {
        return team[index];
    }

    public void AddToTeam(HeroData hero)
    {
        //ถ้าทีมมีตัวนี้แล้ว           และ ไม่ อนุญาตการซ้ำ     ให้ยกเลิกคำสั่ง
        if (team.Contains(hero) && !allowDuplicate) return;
        team.Add(hero); //เพิ่มตัวละครเข้าทีม
    }

    public void RemoveToTeam(HeroData hero)
    {
        //ถ้ามีตัวนี้ ที่ ไม่ (ถ้าไม่มี) ยกเลิก
        if (team.Contains(hero) == false) return;
        team.Remove(hero);
    }

    public void RemoveAtFromTeam(int index)
    {
        //ถ้าลำดับ input นันมากกว่าจำนวนทีม ยกเลิกคำสั่ง (การป้องกัน error)
        if (index > team.Count - 1) return;
        team.RemoveAt(index);
    }

    //ถ้าจะกลับมาใช้ตัวนั้นอง
}