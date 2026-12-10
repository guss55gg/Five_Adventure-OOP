using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroSpawnpoint : MonoBehaviour
{
    public static HeroSpawnpoint Instance { get; private set; } //Static จะมีตัวเดียว และเรียกได้ตรงๆ
    public Transform point
    {
        get
        {
            return m_transform;
        }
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
