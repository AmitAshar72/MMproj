using System;

[Serializable]
public class PlayerData
{
    public string PlayerId;
    public string PlayerName;
    public bool IsLeader;
    public bool IsReady;
    public bool IsSearching;


    public PlayerData(string name)
    {
        PlayerId = Guid.NewGuid().ToString();
        PlayerName = name;
        IsLeader = false;
        IsReady = false;
        IsSearching = false;
    }
}
