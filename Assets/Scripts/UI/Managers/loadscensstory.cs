using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class loadscensstory : MonoBehaviour
{
    public void loadscencancel(string name)
    {
        SceneManager.LoadScene(name);
        Soundmanagers.Instance.PlayMusic(true);
    }
}
