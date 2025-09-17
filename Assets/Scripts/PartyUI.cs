using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PartyUI : MonoBehaviour
{
    public static PartyUI Instance { get; private set; }

    public Transform PlayerListContainer; // assign to VerticalLayout container
    public GameObject PlayerRowPrefab; // assign PlayerRow prefab
    public Button BtnAddPlayer;
    public Button BtnCreateMockParties;
    public Button BtnQueue;

    [SerializeField] private GameObject MatchLobbyPanel;
    [SerializeField] private Transform MatchPlayerListContainer;

    private Dictionary<string, GameObject> rowMap = new Dictionary<string, GameObject>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        BtnAddPlayer.onClick.AddListener(OnAddPlayerClicked);
        BtnCreateMockParties.onClick.AddListener(OnCreateMockClicked);
        BtnQueue.onClick.AddListener(OnQueueClicked);

        RefreshUI();
    }

    public void OnAddPlayerClicked()
    {
        // Simple name generation — replace with input later
        string name = "Player_" + Random.Range(1000, 9999);
        var pd = PartyManager.Instance.AddLocalPlayer(name);
        AddRowFor(pd);
        RefreshQueueButton();
    }

    public void OnCreateMockClicked()
    {
        var mock = PartyManager.Instance.CreateMockParties(3);
        // For Day1 we won't render them as separate parties — leave for Day3
        Debug.Log("Created " + mock.Count + " mock parties (check console).");
    }

    public void OnQueueClicked()
{
    var leader = PartyManager.Instance.LocalParty.GetLeader();
    if (leader != null && leader.PlayerName == "You")
    {
        Debug.Log("Queuing party...");
        StartCoroutine(SimulateMatchmaking());
    }
    else
    {
        Debug.Log("Only the leader can queue the party.");
    }
}

    private IEnumerator SimulateMatchmaking()
    {
        BtnQueue.interactable = false;
        yield return new WaitForSeconds(3f); // simulate search
        Debug.Log("Match Found!");
        ShowMatchLobby();
    }

    private void ShowMatchLobby()
    {
        MatchLobbyPanel.SetActive(true);

        // Clear previous children
        foreach (Transform child in MatchPlayerListContainer)
            Destroy(child.gameObject);

        // Copy members into match lobby UI
        foreach (var m in PartyManager.Instance.LocalParty.Members)
        {
            GameObject row = Instantiate(PlayerRowPrefab, MatchPlayerListContainer);
            var ui = row.GetComponent<PlayerRowUI>();
            ui.Setup(m);
        }
    }
    void AddRowFor(PlayerData pd)
    {
        var go = Instantiate(PlayerRowPrefab, PlayerListContainer);
        var ui = go.GetComponent<PlayerRowUI>();
        ui.Setup(pd);
        rowMap[pd.PlayerId] = go;
    }

    public void OnToggleReady(string playerId)
    {
        PartyManager.Instance.ToggleReady(playerId);
        UpdateRow(playerId);
    }

    public void OnKick(string playerId)
    {
        PartyManager.Instance.RemoveLocalPlayer(playerId);
        if (rowMap.TryGetValue(playerId, out var go))
        {
            Destroy(go);
            rowMap.Remove(playerId);
        }

        // Re-assign leader UI if needed
        var leader = PartyManager.Instance.LocalParty.GetLeader();
        if (leader != null) UpdateAllRows();
        RefreshQueueButton();
    }

    public void OnLeaderSelected(string playerId)
    {
        PartyManager.Instance.AssignLeader(playerId);
        UpdateAllRows(); // refresh everyone’s UI
        RefreshQueueButton(); // queue button only works for leader
    }


    void UpdateRow(string playerId)
    {
        if (!rowMap.TryGetValue(playerId, out var go)) return;
        var ui = go.GetComponent<PlayerRowUI>();
        var pd = PartyManager.Instance.LocalParty.Members.Find(m => m.PlayerId == playerId);
        if (pd != null) ui.Setup(pd);
    }

    void UpdateAllRows()
    {
        foreach (var kv in rowMap)
        {
            var pid = kv.Key;
            var ui = kv.Value.GetComponent<PlayerRowUI>();
            var pd = PartyManager.Instance.LocalParty.Members.Find(m => m.PlayerId == pid);
            if (pd != null) ui.Setup(pd);
        }
    }

    void RefreshUI()
    {
        // Seed UI from current party
        foreach (var m in PartyManager.Instance.LocalParty.Members)
            AddRowFor(m);

        RefreshQueueButton();
    }

    void RefreshQueueButton()
    {
        var leader = PartyManager.Instance.LocalParty.GetLeader();
        BtnQueue.interactable = (leader != null && leader.PlayerName == "You");
    }
}
