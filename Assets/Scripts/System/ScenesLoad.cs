using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesLoad : MonoBehaviour
{
   public void ScensLoad(string scenesName)
    {
        SceneManager.LoadScene(scenesName);
    }

    public static void Load(string scenesName)
    {
        SceneManager.LoadScene(scenesName);
    }
}
