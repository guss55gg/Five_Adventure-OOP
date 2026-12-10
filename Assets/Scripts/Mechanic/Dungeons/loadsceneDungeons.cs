using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

public class LoadsceneDungeons : LoadScene
{
    public static bool isDungeon;
    public override void Load(string sceneName)
    {
        if (!HasTeam()) return;
        Soundmanagers.Instance.PlayMusic(false);
        //some custom code here
        isDungeon = true;
        SceneManager.LoadScene(sceneName);
    }
}
