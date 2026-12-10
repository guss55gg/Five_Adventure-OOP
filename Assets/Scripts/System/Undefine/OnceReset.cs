using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnceReset : MonoBehaviour
{
    public static OnceReset Instance;

    private void Awake()
    {
        if(Instance == null)
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
            PlayerPrefs.SetInt("Unlock", 1);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
}
