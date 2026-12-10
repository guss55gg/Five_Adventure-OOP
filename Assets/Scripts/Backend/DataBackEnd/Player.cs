using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player
{
    public string PlayerID { get; private set; }
    public string PlayerName { get; private set; }
    public string GuildID { get; private set; }

    public Player(string id, string name)
    {
        PlayerID = id;
        PlayerName = name;
        GuildID = null;
    }

    public void JoinGuild(string guildID)
    {
        GuildID = guildID;
    }

    public void LeaveGuild()
    {
        GuildID = null;
    }
}
