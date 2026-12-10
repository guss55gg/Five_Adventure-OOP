using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Buttonclick : MonoBehaviour
{
    public TextMeshProUGUI StageText;
    public GameObject background;
    public UnityEngine.UI.Button[] buttons;
    public GameObject levelButtons;

    public void Init()
    {
        ButtontoArray();
        int currentLevel = PlayerPrefs.GetInt("Unlock");
        print($"Last UnlockLevel: {currentLevel}");
        for (int i = 0; i < buttons.Length; i++)
        {
            if (i < currentLevel)
            {
                buttons[i].interactable = true;
            }
            else
            {
                buttons[i].interactable = false;
            }
        }
    }

    void ButtontoArray()
    {
        int childCount = levelButtons.transform.childCount;
        buttons = new Button[childCount];
        for (int i = 0; i< childCount; i++)
        {
            buttons[i] = levelButtons.transform.GetChild(i).gameObject.GetComponent<Button>();
        }
    }
    public void ClickStage(string names)
    {
        background.SetActive(true);
        StageText.text = names;
    } 

    public void ClickLevelstage(GameObject levelstage)
    {
        levelstage.SetActive(true);
    }
}
