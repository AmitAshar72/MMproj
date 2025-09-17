using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerRowUI : MonoBehaviour
{
    public TMP_Text NameText;
    public GameObject LeaderIcon;
    public Button BtnToggleReady;
    public Button BtnKick;
    public Button BtnMakeLeader;

    private string playerId;

    public void Setup(PlayerData data)
    {
        playerId = data.PlayerId;
        NameText.text = data.PlayerName + (data.IsReady ? " (Ready)" : "");
        LeaderIcon.SetActive(data.IsLeader);

         // Hide the "Make Leader" button if this player is already leader
        if (BtnMakeLeader != null)
            BtnMakeLeader.gameObject.SetActive(!data.IsLeader);
    }

    public void OnToggleReady()
    {
        PartyUI.Instance.OnToggleReady(playerId);
    }

    public void OnKick()
    {
        PartyUI.Instance.OnKick(playerId);
    }

    public void OnSetLeader()
    {
        PartyUI.Instance.OnLeaderSelected(playerId);
    }
}
