using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class canceltitle : MonoBehaviour
{
    public GameObject Sponsertitle;
    public void opentitle()
    {
        Sponsertitle.SetActive(true);
    }
    public void canceltitles()
    {
        Sponsertitle.SetActive(false);
    }
}
