using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Progressbar1 : MonoBehaviour
{
    public static Progressbar1 Instance;

    [SerializeField]
    private TextMeshProUGUI currentLevel;
    [SerializeField]
    private TextMeshProUGUI nextLevel;
    [SerializeField]
    private TextMeshProUGUI bar_text;
    [SerializeField]
    private Image bar_fill;
    [SerializeField]
    private Image bar_outline;
    [SerializeField]
    private Image circle_1;
    [SerializeField]
    private Image circle_2;
    [SerializeField]
    private Color color;
    [SerializeField]
    private Color background_color;

    private Coroutine routine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        InitColor();
        UpdateLevel();

        bar_fill.fillAmount = DBManager.LevelPercentage;
        bar_text.text = ($"{DBManager.exp}/{DBManager.expCap}");
    }



    void InitColor()
    {
        circle_1.color = color;
        circle_2.color = color;

        bar_fill.color = color;
        bar_outline.color = color;

        currentLevel.color = background_color;
        nextLevel.color = color;
    }

    private void UpdateLevel()
    {
        var level = DBManager.levels;
        currentLevel.text = level.ToString();
        nextLevel.text = (level + 1).ToString();
    }

}

