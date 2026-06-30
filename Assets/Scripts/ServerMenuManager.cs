using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ServerMenuManager : MonoBehaviour
{
    [System.Serializable]
    public class ServerData
    {
        public string serverName;
        public string gameMode;
        public string mapName;
        public int actualPlayers;
        public int maxPlayers;
        public bool isPrivate;
        public bool isAvailable;
    }

    public GameObject titlePanel;
    public GameObject serverListPanel;
    public GameObject createGamePanel;
    public GameObject joinGamePanel;

    public Transform serverListContent;
    public GameObject serverRowPrefab;
    public TextMeshProUGUI emptyListText;

    public TMP_InputField createNameInput;
    public Slider playerCountSlider;
    public TextMeshProUGUI playerCountLabel;
    public Toggle privateToggle;
    public TextMeshProUGUI createErrorText;

    public TMP_InputField joinNameInput;
    public TextMeshProUGUI joinErrorText;

    public SessionManager sessionManager;
    public PhotonManager photonManager;

    public string allowedCharacters = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyz0123456789";

    [Min(4)]
    public int sessionNameLength = 6;

    public string sessionName;
    public string customLobbyName;

    private const string customLobbyPrefix = "";

    private List<ServerData> activeServers = new List<ServerData>();

    void Start()
    {
        playerCountSlider.onValueChanged.AddListener(UpdatePlayerCountLabel);
        ShowTitleScreen();
    }

    void UpdatePlayerCountLabel(float value)
    {
        playerCountLabel.text = Mathf.RoundToInt(value).ToString();
    }

    public void StartRandomGame()
    {
        sessionName = GenerateRandomName();
        customLobbyName = customLobbyPrefix + sessionName;
        Debug.Log("[RandomName] Nombre generado: " + sessionName + " | Lobby: " + customLobbyName);
        createNameInput.text = customLobbyName;
    }

    string GenerateRandomName()
    {
        int length = Mathf.Max(4, sessionNameLength);
        StringBuilder sb = new StringBuilder(length);
        for (int i = 0; i < length; i++)
            sb.Append(allowedCharacters[Random.Range(0, allowedCharacters.Length)]);
        return sb.ToString();
    }

    public void ShowTitleScreen()
    {
        titlePanel.SetActive(true);
        serverListPanel.SetActive(false);
        createGamePanel.SetActive(false);
        joinGamePanel.SetActive(false);
    }

    public void OnSearchGame()
    {
        titlePanel.SetActive(false);
        ShowServerList();
    }

    public void OnQuitGame()
    {
        Debug.Log("[ServerLobby] Saliendo del juego...");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void ShowServerList()
    {
        serverListPanel.SetActive(true);
        createGamePanel.SetActive(false);
        joinGamePanel.SetActive(false);
        RefreshServerList();
    }

    public void OpenCreateGamePanel()
    {
        serverListPanel.SetActive(false);
        createGamePanel.SetActive(true);
        joinGamePanel.SetActive(false);
        createNameInput.text = string.Empty;
        createErrorText.gameObject.SetActive(false);
        UpdatePlayerCountLabel(playerCountSlider.value);
    }

    public void OpenJoinGamePanel()
    {
        serverListPanel.SetActive(false);
        createGamePanel.SetActive(false);
        joinGamePanel.SetActive(true);
        joinNameInput.text = string.Empty;
        joinErrorText.gameObject.SetActive(false);
    }

    public void BackToMainMenu()
    {
        ShowTitleScreen();
    }

    public void ConfirmCreateGame()
    {
        string serverName = createNameInput.text.Trim();
        int maxPlayers    = Mathf.RoundToInt(playerCountSlider.value);

        if (string.IsNullOrEmpty(serverName))
        {
            DisplayCreateError("FALTA: Nombre del Servidor");
            return;
        }
        if (maxPlayers < 2)
        {
            DisplayCreateError("FALTA: Número de Jugadores (mínimo 2)");
            return;
        }

        createErrorText.gameObject.SetActive(false);
        Debug.Log($"[ServerLobby] Iniciando partida '{serverName}' | Max: {maxPlayers}");
        photonManager.StartCustomGame(serverName, maxPlayers);
    }

    public void ConfirmJoinGame()
    {
        string targetName = joinNameInput.text.Trim();
        ServerData target = activeServers.Find(s =>
            s.serverName.Equals(targetName, System.StringComparison.OrdinalIgnoreCase) && s.isAvailable);
        if (target == null)
        {
            DisplayJoinError("NO SE ENCUENTRA LA PARTIDA");
            return;
        }
        Debug.Log("[ServerLobby] UNIDO A PARTIDA >> " + target.serverName);
        ShowServerList();
    }

    void RefreshServerList()
    {
        bool isEmpty = activeServers.Count == 0;
        emptyListText.gameObject.SetActive(isEmpty);

        List<SessionManager.SessionData> sessionList = new List<SessionManager.SessionData>();
        foreach (ServerData s in activeServers)
        {
            sessionList.Add(new SessionManager.SessionData
            {
                serverName    = s.serverName,
                gameMode      = s.gameMode,
                mapName       = s.mapName,
                actualPlayers = s.actualPlayers,
                maxPlayers    = s.maxPlayers
            });
        }
        sessionManager.UpdateSessionListOnCanvas(sessionList);
    }

    void DisplayCreateError(string message)
    {
        createErrorText.text = message;
        createErrorText.gameObject.SetActive(true);
    }

    void DisplayJoinError(string message)
    {
        joinErrorText.text = message;
        joinErrorText.gameObject.SetActive(true);
    }
}
