using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DrageHero : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public GameObject Hero;
    public Transform Spawnpoint; //จุดเกิด
    [HideInInspector] public Transform parentToturn;
    [SerializeField] private ThisCard card;


    public static bool IsGameplay;

    private void OnEnable()
    {
        if (!IsGameplay)
        {
            this.enabled = false;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        parentToturn = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(parentToturn);

        //ถ้า DropZone รองรับแล้วเอาออกได้
        SpawnHeroByID(card.ID);
        SelfDestruct(); //ชั่วคราว
        GameObject.Find("Value").GetComponent<Values>().maxcard -= 1;
    }

    private void SpawnHeroByID(int id)
    {
        //Evolution of code

        //Instantiate(Hero, Spawnpoint);
        //Instantiate(Hero, HeroSpawnpoint.Instance.point);
        //var hero = Instantiate(SpawnHero.Instance.GetHeroByIndex(id), HeroSpawnpoint.Instance.point);

        //Current using
        var hero = card.heroCard.SpawnHero(HeroSpawnpoint.Instance.point); //เพราะเราทำการ์ดแล้วยัดข้อมูลกับPrefabไปได้เลย
        if(hero.TryGetComponent(out HeroMinion minion))
        {
            minion.AssignData(card.heroCard);
        }
        hero.transform.position += new Vector3(0, 0, Random.Range(-0.1f, 0.1f)); //สุ่มตำแหน่งในแนวลึกเพื่อให้ตัวละครไม่ซ้อนทับกัน
    }

    private void SelfDestruct()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// Spawn hero from current card ID (สำหรับคลาสนอก)
    /// </summary>
    public void Spawn()
    {
        Instantiate(SpawnHero.Instance.GetHeroByIndex(card.ID), HeroSpawnpoint.Instance.point);
    }
}
