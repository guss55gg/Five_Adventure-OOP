using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnHero : MonoBehaviour
{
    public static SpawnHero Instance { get; private set; }
    public GameObject[] Heroes;
    public GameObject GetHeroByIndex (int index)
    {
        return Heroes[index];
    }

    private Transform m_transform;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        m_transform = transform;
    }

}
