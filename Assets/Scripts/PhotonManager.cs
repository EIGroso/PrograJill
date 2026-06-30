using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;

public class PhotonManager : MonoBehaviour, INetworkRunnerCallbacks
{
    public SessionManager sessionManager;
    public int gameSceneBuildIndex = 1;
    public NetworkPrefabRef jugadorPrefab;

    private NetworkRunner _runner;
    private NetworkSceneManagerDefault _sceneManager;
    private bool _isInLobby = false;

    async void Start()
    {
        DontDestroyOnLoad(gameObject);

        _runner = gameObject.AddComponent<NetworkRunner>();
        _runner.ProvideInput = true;
        _runner.AddCallbacks(this);

        var inputHandler = gameObject.AddComponent<InputHandler>();
        _runner.AddCallbacks(inputHandler);

        _sceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>();

        var lobbyResult = await _runner.JoinSessionLobby(SessionLobby.ClientServer);
        if (lobbyResult.Ok)
        {
            _isInLobby = true;
            Debug.Log("[PhotonManager] Conectado al Lobby.");
        }
        else
        {
            Debug.LogError("[PhotonManager] Error al conectar al Lobby: " + lobbyResult.ShutdownReason);
        }
    }

    public async void StartCustomGame(string serverName, int maxPlayers)
    {
        if (!_isInLobby)
        {
            Debug.LogWarning("[PhotonManager] No conectado al lobby. No se puede crear la partida.");
            return;
        }

        Debug.Log($"[PhotonManager] Creando partida '{serverName}' | Max jugadores: {maxPlayers}");

        var result = await _runner.StartGame(new StartGameArgs
        {
            GameMode     = GameMode.Host,
            SessionName  = serverName,
            PlayerCount  = maxPlayers,
            Scene        = SceneRef.FromIndex(gameSceneBuildIndex),
            SceneManager = _sceneManager,
            SessionProperties = new Dictionary<string, SessionProperty>
            {
                { "gm",  "Aleatorio" },
                { "map", "Default"   }
            }
        });

        if (!result.Ok)
            Debug.LogError("[PhotonManager] Error al crear partida: " + result.ShutdownReason);
    }

    public async void JoinSpecificSession(string sessionName)
    {
        Debug.Log("[PhotonManager] Intentando unirse a: " + sessionName);
        var result = await _runner.StartGame(new StartGameArgs
        {
            GameMode     = GameMode.Client,
            SessionName  = sessionName,
            SceneManager = _sceneManager
        });
        if (!result.Ok)
            Debug.LogError("[PhotonManager] Error al unirse. Razon: " + result.ShutdownReason);
    }

    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
    {
        Debug.Log("[PhotonManager] Lista actualizada: " + sessionList.Count + " sesion(es).");
        if (sessionManager != null)
            sessionManager.UpdateSessionListOnCanvas(sessionList);
    }

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (!runner.IsServer) return;

        var spawnManager = FindFirstObjectByType<SpawnManager>();
        if (spawnManager == null || spawnManager.spawnPoints == null || spawnManager.spawnPoints.Length == 0)
        {
            Debug.LogWarning("[PhotonManager] No hay SpawnManager o spawn points disponibles.");
            return;
        }

        Transform spawn = spawnManager.spawnPoints[UnityEngine.Random.Range(0, spawnManager.spawnPoints.Length)];
        var obj = runner.Spawn(jugadorPrefab, spawn.position, spawn.rotation, player);
        runner.SetPlayerObject(player, obj);
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        if (!runner.IsServer) return;
        if (runner.TryGetPlayerObject(player, out var obj))
            runner.Despawn(obj);
    }
    public void OnInput(NetworkRunner runner, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        Debug.LogWarning("[PhotonManager] Shutdown: " + shutdownReason);
    }
    public void OnConnectedToServer(NetworkRunner runner)
    {
        Debug.Log("[PhotonManager] Conectado al servidor.");
    }
    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
        Debug.LogWarning("[PhotonManager] Desconectado: " + reason);
    }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
    {
        Debug.LogError("[PhotonManager] Conexion fallida: " + reason);
    }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    public void OnSceneLoadDone(NetworkRunner runner) { }
    public void OnSceneLoadStart(NetworkRunner runner) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
}
