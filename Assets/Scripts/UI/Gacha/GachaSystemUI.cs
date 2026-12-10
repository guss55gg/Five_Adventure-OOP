using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GachaSystemUI : MonoBehaviour
{
    public GameObject card;
    public Transform container;
    private List<GameObject> spawnedCard;
    public HeroTable heroTable;

    public GameObject panel;
    public bool instant;
    public float delayPerCard;

    public bool autoDisable;
    public float disableTime = 1;

    private void Start()
    {
        spawnedCard = new List<GameObject>();
        GachaSystem.Instance.OnResults += DisplayResult;
    }

    private void ClearUI()
    {
        for (int i = 0; i < spawnedCard.Count; i++)
        {
            Destroy(spawnedCard[i]);
        }
    }

    public void DisplayResult(GachaItem[] items)
    {
        ClearUI(); //ล้างตัวละครชุดก่อนหน้าที่สุ่มได้
        panel.SetActive(true); //เปิดหน้าต่าง
        if (instant) //โชว์ทันทีไม่มีดีเลย์
        {
            for (int i = 0; i < items.Length; i++)
            {
                var cardUI = Instantiate(card, container);
                if (cardUI.TryGetComponent(out ThisCard cardInfo))
                {
                    var item = items[i];
                    var heroData = heroTable.GetHeroByID(item.ItemID);
                    cardInfo.SetIcon(heroData.icon);
                }
                spawnedCard.Add(cardUI);
            }
            if (autoDisable)
            {
                StartCoroutine(AutoDisable());
            }
        }
        else
        {
            StartCoroutine(DelayDisplay(delayPerCard, items));
        }
    }

    private IEnumerator DelayDisplay(float delay, GachaItem[] data)
    {
        int count = 0;
        while (count < data.Length)
        {
            var cardUI = Instantiate(card, container);
            if (cardUI.TryGetComponent(out ThisCard cardInfo))
            {
                var item = data[count];
                var heroData = heroTable.GetHeroByID(item.ItemID);
                cardInfo.SetIcon(heroData.icon);
            }
            spawnedCard.Add(cardUI);
            count++;
            yield return new WaitForSeconds(delay);
        }
        if (autoDisable)
        {
            StartCoroutine(AutoDisable());
        }
    }

    private IEnumerator AutoDisable()
    {
        yield return new WaitForSeconds(disableTime);
        panel.SetActive(false); 
    }
}
