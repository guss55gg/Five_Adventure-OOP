using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Setting : MonoBehaviour
{
    public GameObject setting;
    public void settingopen()
    {
        setting.SetActive(true);
    }
    public void settingout()
    {
        setting.SetActive(false);
    }

    public void outGame()
    {
        Application.Quit();
    }
}
