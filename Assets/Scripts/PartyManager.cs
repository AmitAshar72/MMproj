using System.Collections.Generic;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance { get; private set; }

    public Party LocalParty { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        LocalParty = new Party();

        // Add the local player ("You") on start
        var me = new PlayerData("You");
        LocalParty.AddPlayer(me);
    }

    void Start()
    {
        // // Add the local player ("You") on start
        // var me = new PlayerData("You");
        // LocalParty.AddPlayer(me);
    }

    // Add a player with a name (used by UI)
    public PlayerData AddLocalPlayer(string name)
    {
        var p = new PlayerData(name);
        LocalParty.AddPlayer(p);
        return p;
    }

    public void RemoveLocalPlayer(string playerId)
    {
        LocalParty.RemovePlayer(playerId);
    }

    public void AssignLeader(string playerId)
    {
        LocalParty.AssignLeader(playerId);
    }

    public void ToggleReady(string playerId)
    {
        LocalParty.ToggleReady(playerId);
    }

    // Create mock parties (for a future matchmaking view)
    public List<Party> CreateMockParties(int count)
    {
        var result = new List<Party>();
        for (int i = 0; i < count; i++)
        {
            var p = new Party();
            p.AddPlayer(new PlayerData($"Leader_{i}"));
            p.AddPlayer(new PlayerData($"Member_{i}_A"));
            p.AddPlayer(new PlayerData($"Member_{i}_B"));
            result.Add(p);
        }
        return result;
    }
}
