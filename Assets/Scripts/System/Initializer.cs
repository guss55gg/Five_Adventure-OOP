using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Initializer : MonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private string nextScene;
    private void Awake()
    {
        DontDestroyOnLoad(target);
        ScenesLoad.Load(nextScene);
    }
}
