using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SessionEntry : MonoBehaviour
{
    public TextMeshProUGUI serverNameText;
    public TextMeshProUGUI playersText;
    public TextMeshProUGUI gameModeText;
    public TextMeshProUGUI mapNameText;
    public Button joinButton;

    private string _sessionName;
    private PhotonManager _photonManager;

    public void SetInfo(string serverName, string gameMode, string mapName, int actualPlayers, int maxPlayers, PhotonManager photonManager)
    {
        _sessionName    = serverName;
        _photonManager  = photonManager;
        serverNameText.text = serverName;
        gameModeText.text   = gameMode;
        mapNameText.text    = mapName;
        playersText.text    = "Jugadores: " + actualPlayers + "/" + maxPlayers;
        joinButton.onClick.RemoveAllListeners();
        joinButton.onClick.AddListener(OnJoinPressed);
    }

    void OnJoinPressed()
    {
        _photonManager.JoinSpecificSession(_sessionName);
    }
}
