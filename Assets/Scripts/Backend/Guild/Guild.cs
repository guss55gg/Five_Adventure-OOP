using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Guild
{
    public string GuildID { get; private set; }
    public string GuildName { get; private set; }
    public string GuildLeader { get; private set; }
    public List<string> Members { get; private set; }
    public int GuildLevel { get; private set; }
    public int GuildExperience { get; private set; }
    public string Announcements { get; private set; }

    public Guild(string id, string name, string leader)
    {
        GuildID = id;
        GuildName = name;
        GuildLeader = leader;
        Members = new List<string> { leader };
        GuildLevel = 1;
        GuildExperience = 0;
        Announcements = "";
    }

    public void AddMember(string memberID)
    {
        if (!Members.Contains(memberID))
        {
            Members.Add(memberID);
        }
    }

    public void RemoveMember(string memberID)
    {
        if (Members.Contains(memberID))
        {
            Members.Remove(memberID);
        }
    }

    public void SetAnnouncement(string announcement)
    {
        Announcements = announcement;
    }

    public void AddExperience(int amount)
    {
        GuildExperience += amount;
        // Add logic to handle level up if necessary
    }
}
