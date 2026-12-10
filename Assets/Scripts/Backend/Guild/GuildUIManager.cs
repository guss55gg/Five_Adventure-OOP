using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuildUIManager : MonoBehaviour
{
    public InputField guildNameInput;
    public Button createGuildButton;

    void Start()
    {
        createGuildButton.onClick.AddListener(CreateGuild);
    }

    //ถ้ากดปุ่มอย่างเดียว ก็เป็น private ถ้าจะสร้างกิลจากวิธีอื่นก็เป้น public
    private void CreateGuild()
    {
        string guildName = guildNameInput.text;
        if (!string.IsNullOrEmpty(guildName))
        {
            var player = DBManager.currentPlayer;
            // Implement logic to create guild and assign player as leader
            string guildID = System.Guid.NewGuid().ToString(); // Example Guild ID
            Guild newGuild = new Guild(guildID, guildName, player.PlayerID); // Assuming player is the current player object
            // Add new guild to guild list and update UI
            StartCoroutine(GuildAPI.CreateGuild(guildName,player.PlayerID));
            //ไม่ครบ แต่ช่างมันก่อนละกัน
        }
    }

    public void JoinGuild(string guildID)
    {
        //Implement logic to join 
    }
}