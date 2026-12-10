using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("Inventory")]
    public GameObject prefab;
    public Transform container;
    private List<GameObject> spawnedCard;
    private HeroData[] cache;

    [Header("Equipment")]
    public Image currentSelect;
    public TextMeshProUGUI currentAmount;
    public TextMeshProUGUI cardStats;
    public Button equipBtn;
    public Button unequipBtn;
    public Button addBtn;
    private int selectIndex;
    public GameObject titlehero;
    public int maxcardteam;

    [Header("Team")]
    public Transform teamContainer; //กล่องใส่ตัวละครหลายตัว
    private List<GameObject> spawnedTeamCard;
    private void Start()
    {
        spawnedCard = new List<GameObject>();
        spawnedTeamCard = new List<GameObject>();
        Inventorys.Instance.OnAddHero += LoadData;
        LoadData();
        /*
        equipBtn.onClick.AddListener(EquipCard);
        unequipBtn.onClick.AddListener(UnequipCard);
        */
        var currentTeam = EquipmentManager.Instance.TeamCount;
        if (currentTeam > 0)
        {
            var array = EquipmentManager.Instance.Team;
            for (int i = 0; i < currentTeam; i++)
            {
                var card = Instantiate(prefab, teamContainer);
                if (card.TryGetComponent(out ThisCard card2))
                {
                    card2.SetData(array[i]);
                }
                var team = card.AddComponent<CardEquip>();
                spawnedTeamCard.Add(card);
                int index = spawnedTeamCard.Count - 1;
                GameObject entity = card;
                team.AddListener(delegate { RemoveCard(index, entity); }); //คลิกแล้วเอาออกทีม โดยการ์ดทีมจะจำลำดับของตัวเองได้ ทำให้ทำลายได้ถูกตำแหน่ง
            }
        }
        addBtn.onClick.AddListener(EquipCard);
    }

    private void SelectCard(int index)
    {
        titlehero.SetActive(true);
        selectIndex = index;
        var data = cache[index];
        currentSelect.sprite = data.icon;
        currentAmount.text = $"x{Inventorys.Instance.GetAmountByID(cache[index].HeroId)}";
        cardStats.text = data.GetStatus().ToString();
    }

    private void EquipCard()
    {
        var data = cache[selectIndex];
        if (Inventorys.Instance.HasItem(data) == false) return; //ไม่มีเหลือแล้ว
        maxcardteam += 1;
        if (spawnedTeamCard.Count >= 10) return; //มีการ์ดมากหรือเท่ากับ max ให้ออกฟังก์ชั่นนี้
        EquipmentManager.Instance.AddToTeam(data);
        Inventorys.Instance.RemoveItem(data); //ลบจำนวน
        var card = Instantiate(prefab, teamContainer);
        if (card.TryGetComponent(out ThisCard card2))
        {
            card2.SetData(data);
        }
        var team = card.AddComponent<CardEquip>();
        spawnedTeamCard.Add(card);
        int index = spawnedTeamCard.Count - 1;
        GameObject entity = card;
        team.AddListener(delegate { RemoveCard(index, entity); }); //คลิกแล้วเอาออกทีม โดยการ์ดทีมจะจำลำดับของตัวเองได้ ทำให้ทำลายได้ถูกตำแหน่ง
        titlehero.SetActive(false);
    }

    /*
    private void UnequipCard()
    {
        EquipmentManager.Instance.RemoveToTeam(cache[selectIndex]);
        titlehero.SetActive(false);
    }
    */

    private void RemoveCard(int index,GameObject entity)
    {
        if (maxcardteam == 0) return; //ป้องกันทะลุ
        maxcardteam -= 1;
        Inventorys.Instance.AddItem(EquipmentManager.Instance.GetAtIndex(index)); //คืนจำนวน จากที่ลดไปตอนใส่
        EquipmentManager.Instance.RemoveAtFromTeam(index);
        Destroy(entity);
        spawnedTeamCard.Remove(entity);

    }

    public void LoadData()
    {
        for (int i = 0; i < spawnedCard.Count; i++)
        {
            Destroy(spawnedCard[i]);
        }
        spawnedCard.Clear();

        var data = Inventorys.Instance.GetDatas();
        cache = data;
        for (int i = 0; i < data.Length; i++)
        {
            var card = Instantiate(prefab, container);
            if(card.TryGetComponent(out ThisCard card2))
            {
                card2.SetData(data[i]);
            }
            var equip = card.AddComponent<CardEquip>(); //Re-use ThisCard ด้วยการเสริมคลาสนี้
            int index = i; //จำเป็นต้องประกาศตัวแปร ไม่งั้น   vข้างล่างนี้ มันใช้เลขตามลำดับไม่ได้
            equip.AddListener(delegate { SelectCard(index); }); //ใส่อีเว้นคลิกการ์ดที่ n (จำนวนใดๆตามลำดับ)
            spawnedCard.Add(card);
            //card.SendMessage("SetData", data[i].icon); //สมมุติไว้ก่อน มันต้องมีคลาสที่ไว้รองรับการใส่รูป
        }
    }
}
