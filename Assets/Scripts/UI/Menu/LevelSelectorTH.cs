using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelSelectorTH : LoadScene
{
    public static int selectedLevel;
    public int level;
    public TextMeshProUGUI levelText;

    void Start()
    {
        levelText.text = level.ToString();
    }

    public override void Load(string sceneName)
    {
        if (HasTeam() == false) return; //ไม่จัดทีมไม่ให้เล่น ป้องกันerrorเสกไม่ได้เพราะไม่มีทีม
        selectedLevel = level;
        print($"SEL LEVL:" + selectedLevel);
        if (LoadsceneDungeons.isDungeon) LoadsceneDungeons.isDungeon = false;
        Soundmanagers.Instance.PlayMusic(false);
        SceneManager.LoadScene("ScreenSelectGameplayTH");
    }
}
