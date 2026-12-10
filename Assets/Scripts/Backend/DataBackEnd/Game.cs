using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Game : MonoBehaviour
{
    private enum GameMode
    {
        Offline,
        Online
    }
    [SerializeField] private GameMode gameMode;

    public TextMeshProUGUI playerDisplay;
    public TextMeshProUGUI scoreDisplay;
    public TextMeshProUGUI goldDisplay;
    public TextMeshProUGUI crystalDisplay;
    public TextMeshProUGUI dimondDisplay;


    private void Awake()
    {
        switch (gameMode)
        {
            case GameMode.Offline:
                break;
            case GameMode.Online:
                if (DBManager.username == null)
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene(defaultScene);
                }
                if (playerDisplay != null) playerDisplay.text = DBManager.username;
                break;
            default:
                break;
        }
        if(goldDisplay != null) goldDisplay.text = DBManager.gold.ToString();
        if(crystalDisplay != null) crystalDisplay.text = DBManager.crystal.ToString();
        if(dimondDisplay != null) dimondDisplay.text = DBManager.dimond.ToString();
    }

    private void Update()
    {
        if(scoreDisplay != null) scoreDisplay.text = DBManager.star.ToString();
        if (goldDisplay != null) goldDisplay.text = DBManager.gold.ToString();
        if (crystalDisplay != null) crystalDisplay.text = DBManager.crystal.ToString();
        if (dimondDisplay != null) dimondDisplay.text = DBManager.dimond.ToString();
    }

    public void CallSaveData()
    {
        switch (gameMode)
        {
            case GameMode.Offline:
                Application.Quit();
                break;
            case GameMode.Online:
                StartCoroutine(SavePlayerData());
                Application.Quit();
                break;
            default:
                break;
        }
    }

    private const string defaultScene = "MainMenu";

    IEnumerator SavePlayerData()
    {
        WWWForm from = new WWWForm();
        from.AddField("name", DBManager.username);
        from.AddField("score", DBManager.star);
        from.AddField("levels", DBManager.levels);
        from.AddField("crystal", DBManager.crystal);
        from.AddField("dimond", DBManager.dimond);
        from.AddField("gold", DBManager.gold);

        WWW www = new WWW("http://localhost/sqlconnect/savedata.php", from);
        yield return www;
        if (www.text == "0")
        {
            Debug.Log("Game Saved");
        }
        else
        {
            Debug.Log("Save failed. Erorr #" + www.text);
        }
        DBManager.LogOut();
        UnityEngine.SceneManagement.SceneManager.LoadScene(defaultScene);

    }

    public void IncreaseScore()
    {
        scoreDisplay.text = "Score : " + DBManager.star;
    }

}
