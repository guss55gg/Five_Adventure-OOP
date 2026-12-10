using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class UI : MonoBehaviour
{
    public GameObject objects;

    public void gameobjectVisiblefale()
    {
        objects.SetActive(false);
    }

    public void gameobjectVisibletrue()
    {
        objects.SetActive(true);
    }
}
