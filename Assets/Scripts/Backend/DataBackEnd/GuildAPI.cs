using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class GuildAPI : MonoBehaviour
{
    const string createGuildURL = "https://yourapi.com/createGuild";

    public static IEnumerator CreateGuild(string guildName, string playerID)
    {
        WWWForm form = new WWWForm();
        form.AddField("guildName", guildName);
        form.AddField("playerID", playerID);

        using (UnityWebRequest www = UnityWebRequest.Post(createGuildURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(www.error);
            }
            else
            {
                Debug.Log("Guild Created Successfully");
                // Handle the response
            }
        }
    }
}
