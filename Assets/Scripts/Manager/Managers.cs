using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mangagers : MonoBehaviour
{
    public GameObject Events;

    public void openEvent()
    {
        Events.SetActive(true);
    }
    
    public void cancleEvent()
    {
        Events.SetActive(false);
    }
}
