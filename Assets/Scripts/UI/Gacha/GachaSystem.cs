using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class GachaSystem : MonoBehaviour
{
    public static GachaSystem Instance;
    public TextMeshProUGUI Gold;

    [SerializeField] private GachaTable gachaHero;

    public event Action<GachaItem[]> OnResults;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject); 
    }

    private void Update()
    {
        Gold.text = DBManager.gold.ToString();
    }


    //สุ่มหลายครั้งในทีเดียว
    public GachaItem[] RandomMultiple(int amount)
    {
        List<GachaItem> randomItems = new List<GachaItem>(amount);
        for (int i = 0; i < amount; i++)
        {
            randomItems.Add(GetRandomGachaItem());
        }
        var result = randomItems.ToArray();
        OnResults?.Invoke(result);
        return result;
    }

    //สุ่มกาชาแล้วได้ กาชา
    public GachaItem GetRandomGachaItem()
    {
        float totalDropRate = 0f;
        var heroes = gachaHero.GetAllItem();
        foreach (var item in heroes)
        {
            totalDropRate += item.dropRate;
        }

        float randomValue = Random.Range(0f, totalDropRate);
        float cumulativeDropRate = 0f;

        foreach (var item in heroes)
        {
            cumulativeDropRate += item.dropRate;

            if (randomValue <= cumulativeDropRate)
            {
                return item;
            }
        }

        // ในกรณีที่ไม่พบไอเทมที่ตรงกับ randomValue (ควรจะไม่เกิดขึ้น)
        Debug.LogWarning("No item found for random value: " + randomValue);
        return null;
    }
            
}

