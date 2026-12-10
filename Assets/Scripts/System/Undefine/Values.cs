using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Values : MonoBehaviour
{
    public static Values Instance;

    public int interval = 1;
    public int totatlScore = 0; 
    public int sessionScore; 
    public float nextTime = 0;
    public int maxcard = 10;
    public int money = 150;
    [SerializeField] TextMeshProUGUI Money;
    [SerializeField] TextMeshProUGUI Score;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        Instance = null;
    }

    private void Start()
    {
        InvokeRepeating("GiveMoney", 2f, 2f);
    }

    public void Update()
    {
        Money.text = money.ToString();
        Score.text = sessionScore.ToString();
    }

    void GiveMoney()
    {
        money += 15;
    }
}
