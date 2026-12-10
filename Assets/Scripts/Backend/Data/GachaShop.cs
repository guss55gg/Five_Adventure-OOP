using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GachaShop : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI goldText;
    [SerializeField] public int gold;
    void Start()
    {
        gold = 50;

        gold = PlayerPrefs.GetInt("gold", 50);

    }

    // Update is called once per frame
    void Update()
    {
        goldText.text = gold.ToString();   
    }

    public void Buy5()
    {
        if (gold >= 5)
        {
            gold -= 5;

            PlayerPrefs.SetInt("gold", gold);
        }
    }
}
