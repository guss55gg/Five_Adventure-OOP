using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI playerDisplay;
    private void Start()
    {
        if (DBManager.LoggedIn)
        {
            playerDisplay.text = "Player: " + DBManager.username;
        }
    }
    public void GoToRegisterandLogin(string name)
    {
        SceneManager.LoadScene(name);
    }

    public void GoToGame(string name)
    {
        SceneManager.LoadScene(name);
    }
}
