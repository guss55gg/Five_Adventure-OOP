using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Cancel : MonoBehaviour
{
    public GameObject background;
    public void ClickStage(string names)
    {
        background.SetActive(false);
    }

    public void ClickLevelstage(GameObject levelstage)
    {
        levelstage.SetActive(false);
    }
}
