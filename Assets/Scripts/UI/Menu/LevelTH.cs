using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelTH : MonoBehaviour
{
    public TextMeshProUGUI text;
    public int level;
    private void Awake()
    {
        level = LevelSelectorTH.selectedLevel;
    }
    private void Start()
    {
        text.text = "" + level.ToString();
    }
    public void ScensLoad(string name)
    {
        SceneManager.LoadScene(name);
    }
}
