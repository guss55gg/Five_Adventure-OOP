using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public int currentLevel;
    private HashSet<int> unlockLevels;
    private int maxLevelUnlocked;

    private void Awake()
    {
        Instance = this;
        unlockLevels = new HashSet<int>();
        if (PlayerPrefs.HasKey("Unlock") == false)
        {
            PlayerPrefs.SetInt("Unlock", 0);
        }
        int lastUnlockLevel = PlayerPrefs.GetInt("Unlock");
        for (int i = 0; i < lastUnlockLevel; i++)
        {
            UnlockLevel(i);
        }
        maxLevelUnlocked = lastUnlockLevel;
        DBManager.PlayerSpawn();
    }

    //¿Ñ§¡ìªÑè¹à«çµÇèÒ¡ÓÅÑ§àÅè¹´èÒ¹äË¹ (»Ñ¨¨ØºÑ¹)
    public void PlayLevel(int level)
    {
        currentLevel = level;
    }

    //¿Ñ§¡ìªÑè¹àªç¤ÇèÒ»Å´ÅçÍ¤ËÃ×ÍäÁè
    public bool IsLevelAvailalbe(int level)
    {
        return unlockLevels.Contains(level);
    }

    //¿Ñ§¡ìªÑè¹»Å´ÅçÍ¤´èÒ¹ (»éÍ§¡Ñ¹´èÒ¹«éÓáÅéÇ)
    public void UnlockLevel(params int[] levels)
    {
        for (int i = 0; i < levels.Length; i++)
        {
            if (unlockLevels.Contains(levels[i]))
            {
                //Already unlocked
            }
            else
            {
                //Unlock new level
                unlockLevels.Add(levels[i]);
            }
            maxLevelUnlocked = Mathf.Max(maxLevelUnlocked, levels[i]);
        }
    }

    //ª¹Ð´èÒ¹¹Ñé¹
    public void WinCurrentLevel()
    {
        UnlockLevel(currentLevel++);
    }
}
