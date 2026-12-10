using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "New Gacha", menuName = "Custom/Gacha/Create Item")]
public class GachaItem : ScriptableObject  //ทำให้เป็นกลาง เพราะจะไอเท็มหรือฮีโร่ก็สุ่มได้
{
    public int ItemID; //foreign key
    //public Sprite icon; ไอคอนหลายที่เกิน ถ้ากรณีเป็นโฆษณาแพ็คเกจน่าจะได้อยู่ แต่ถ้ามันตามตัวละครก็คงต้องlinkตรงๆ
    public int rarity; // ระดับความหายาก (เช่น 1 ถึง 5)
    public float dropRate;
}
