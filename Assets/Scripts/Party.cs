using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Party
{
    public string PartyId;
    public List<PlayerData> Members = new List<PlayerData>();

    public Party()
    {
        PartyId = System.Guid.NewGuid().ToString();
    }

    public PlayerData GetLeader()
    {
        var leader = Members.FirstOrDefault(m => m.IsLeader);
        if (leader == null && Members.Count > 0)
        {
            Members[0].IsLeader = true;
            leader = Members[0];
        }
        return leader;
    }

    public void AddPlayer(PlayerData p)
    {
        if (Members.Count == 0)
            p.IsLeader = true;
        Members.Add(p);
    }

   public void RemovePlayer(string playerId)
{
    var p = Members.FirstOrDefault(m => m.PlayerId == playerId);
    if (p != null)
    {
        Debug.Log("Removing player: " + p.PlayerName);
        bool wasLeader = p.IsLeader;
        Members.Remove(p);
        Debug.Log("Remaining members: " + Members.Count);

        if (wasLeader && Members.Count > 0)
        {
            Members[0].IsLeader = true;
            Debug.Log("New leader: " + Members[0].PlayerName);
        }
    }
    else
    {
        Debug.Log("No player found with id: " + playerId);
    }
}


    public void AssignLeader(string playerId)
    {
        foreach (var m in Members) m.IsLeader = false;
        var target = Members.FirstOrDefault(m => m.PlayerId == playerId);
        if (target != null) target.IsLeader = true;
    }

    public void ToggleReady(string playerId)
    {
        var p = Members.FirstOrDefault(m => m.PlayerId == playerId);
        if (p != null) p.IsReady = !p.IsReady;
    }
}
