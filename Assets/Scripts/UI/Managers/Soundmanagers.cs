using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soundmanagers : MonoBehaviour
{
    public static Soundmanagers Instance;
    [SerializeField] AudioSource music;

    void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayMusic(true);
    }

    public void PlayMusic(bool musicplay)
    {
        if (musicplay == true)
        {
            music.Play();
        }
        else
        {
            music.Stop();
        }
    }
}
