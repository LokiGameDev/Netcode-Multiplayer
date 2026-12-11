using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Tracks the shared game state and player readiness.</summary>
public class GameStateManager : NetworkBehaviour
{
    private static GameStateManager instance;
    public static GameStateManager Instance
    {
        get
        {
            if(instance==null)
            {
                Debug.LogError("Game State Manager is null");
            }
            return instance;
        }
    }

    /// <summary>Registers this component as the active game-state manager.</summary>
    private void Awake()
    {
        if(instance!=null & instance!=this) Destroy(this);

        if(instance==null) instance = this;
    }

    public NetworkVariable<int> playerCount = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    NetworkVariable<int> maxPlayerCount = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    NetworkVariable<int> currentAlivePlayers = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    NetworkVariable<int> currentNonCrippledPlayers = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    NetworkVariable<GameState> currentGameState = new NetworkVariable<GameState>(
        GameState.None,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public NetworkList<FixedString64Bytes> playerWaitingList =
        new NetworkList<FixedString64Bytes>(
            null,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    [SerializeField] private SpectateCamera spectateCamera;

    private Dictionary<ulong, string> InGamePlayersList = new();

    public UnityEvent playercountChanged;

    /// <summary>Subscribes to network callbacks and initializes the host state.</summary>
    public override void OnNetworkSpawn()
    {
        currentGameState.OnValueChanged += OnGameStateChanged;
        playerCount.OnValueChanged += PlayerCountChanged;

        if(!IsServer) return;

        NetworkManager.Singleton.OnClientConnectedCallback += PlayerConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += PlayerDisconnected;
        
        playerCount.Value += 1;
        currentAlivePlayers.Value += 1;
        currentNonCrippledPlayers.Value += 1;
        maxPlayerCount.Value = HostSingleton.Instance.GameManager.currentLobby.MaxPlayers;
        PlayerJoined(HostSingleton.Instance.GameManager.NetworkServer.GetUserDataByClientId(OwnerClientId).userName);
        currentGameState.Value = GameState.WaitingForPlayers;
    }

    /// <summary>Unsubscribes from network callbacks when the object despawns.</summary>
    public override void OnNetworkDespawn()
    {
        if(!IsServer) return;

        NetworkManager.Singleton.OnClientConnectedCallback -= PlayerConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback -= PlayerDisconnected;
    }

    /// <summary>Applies the current state to the local UI.</summary>
    public void Start()
    {
        OnGameStateChanged(currentGameState.Value, currentGameState.Value);

        foreach (var prefab in NetworkManager.Singleton.NetworkConfig.Prefabs.Prefabs)
        {
            Debug.Log(
                $"Registered NetworkPrefab: {prefab.Prefab.name} | " +
                $"Hash: {prefab.SourcePrefabGlobalObjectIdHash}"
            );
        }

        if(!IsServer) return;

        foreach(var client in NetworkManager.Singleton.ConnectedClientsIds)
        {
            UserData user = HostSingleton.Instance.GameManager.NetworkServer.GetUserDataByClientId(client);

            InGamePlayersList[client] = user.userName;
        }
    }

    /// <summary>Adds a connected player and starts the game when the lobby is full.</summary>
    private void PlayerConnected(ulong obj)
    {
        playerCount.Value += 1;
        currentAlivePlayers.Value += 1;
        currentNonCrippledPlayers.Value += 1;
        UserData user = HostSingleton.Instance.GameManager.NetworkServer.GetUserDataByClientId(obj);
        InGamePlayersList[obj] = user.userName;
        PlayerJoined(user.userName);
        if(playerCount.Value >= maxPlayerCount.Value) StartTheGame();
    }

    /// <summary>Removes a disconnected player from the count.</summary>
    private void PlayerDisconnected(ulong obj)
    {
        PlayerLeftNotificationRpc(InGamePlayersList[obj]);
        PlayerLeft(InGamePlayersList[obj]);
        InGamePlayersList.Remove(obj);
        playerCount.Value -= 1;
        currentAlivePlayers.Value -= 1;
        currentNonCrippledPlayers.Value -= 1;
        Debug.Log($"[GAME STATE MANAGER] Plyers: {playerCount.Value}, Alive: {currentAlivePlayers.Value}");
    }

    [Rpc(SendTo.Everyone)]
    private void PlayerLeftNotificationRpc(string name)
    {
        UIManager.Instance.PlayerLeftNotification(name);
    }

    /// <summary>Updates the UI when the networked game state changes.</summary>
    private void OnGameStateChanged(GameState previous, GameState current)
    {
        Debug.Log($"Game State: {previous} -> {current}");

        switch (current)
        {
            case GameState.WaitingForPlayers:
                ShowWaitingUI();
                break;

            case GameState.Playing:
                StartGame();
                break;

            case GameState.GameWon:
                ShowGameWonUI();
                break;
            case GameState.GameLost:
                ShowGameLostUI();
                break;
            case GameState.Loading:
                ShowLoadingUI();
                break;
        }
    }

    /// <summary>Shows the waiting-for-players panel.</summary>
    private void ShowWaitingUI()
    {
        UIManager.Instance.ShowCurrentPanel(GameState.WaitingForPlayers);
    }

    /// <summary>Shows the active gameplay panel.</summary>
    private void StartGame()
    {
        UIManager.Instance.ShowCurrentPanel(GameState.Playing);
        
        if(!IsHost) return;
        HostSingleton.Instance.GameManager.UpdateLobbyOptions(true);
    }

    /// <summary>Shows the game-won panel.</summary>
    private void ShowGameWonUI()
    {
        UIManager.Instance.ShowCurrentPanel(GameState.GameWon);

        AchievementManager.Instance.Unlock("FIRST_WIN");
    }

    /// <summary>Shows the game-lost panel.</summary>
    private void ShowGameLostUI()
    {
        UIManager.Instance.ShowCurrentPanel(GameState.GameLost);

        AchievementManager.Instance.Unlock("FIRST_LOSE");
    }

    /// <summary>Shows the loading panel.</summary>
    private void ShowLoadingUI()
    {
        UIManager.Instance.ShowCurrentPanel(GameState.Loading);
    }

    /// <summary>Notifies the UI that the player count changed.</summary>
    private void PlayerCountChanged(int a, int b)
    {
        playercountChanged?.Invoke();
    }

    /// <summary>Returns the current number of players.</summary>
    public int CurrentPlayerCount()
    {
        return playerCount.Value;
    }

    /// <summary>Returns the lobby's maximum player count.</summary>
    public int MaxPlayerInLobby()
    {
        return maxPlayerCount.Value;
    }

    public GameState GetCurrentGameState()
    {
        return currentGameState.Value;
    }

    /// <summary>Begins the short loading phase before gameplay.</summary>
    public void StartTheGame()
    {
        currentGameState.Value = GameState.Loading;
        List<FixedString64Bytes> players = new();

        foreach(var pl in playerWaitingList)
        {
            players.Add(pl.Value);
        }

        SendPlayerListToAllClientsRpc(players.ToArray());

        StartCoroutine(LoadingPanelTimer());
    }

    [Rpc(SendTo.Everyone)]
    private void SendPlayerListToAllClientsRpc(FixedString64Bytes[] players)
    {
        UIManager.Instance.FillTheCurrentPlayerList(players);
        SetSpectateCameraTargets();

        AchievementManager.Instance.Unlock("FIRST_GAME");
        AudioManager.Instance.StopMusic();
    }

    private void SetSpectateCameraTargets()
    {
        List<Transform> playerTransforms = new();

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.PlayerObject != null)
            {
                playerTransforms.Add(client.PlayerObject.transform);
            }
        }

        spectateCamera.SetTargets(playerTransforms);
    }

    /// <summary>Waits briefly before switching to the playing state.</summary>
    private IEnumerator LoadingPanelTimer()
    {
        yield return new WaitForSeconds(2);
        currentGameState.Value = GameState.Playing;
    }

    /// <summary>Sets the final game state when the match ends.</summary>
    /// <param name="gameState">Winning or losing state to apply.</param>
    public void GameFinished(GameState gameState)
    {
        AudioManager.Instance.ResumeMusic();

        if(!IsHost) return;

        if(gameState == GameState.GameWon)
        {
            if(TaskManager.Instance.AllTasksCompleted && MonsterManager.Instance.AllMonsterExorcised)
            {
                currentGameState.Value = GameState.GameWon;
            }
            else
            {
                if(TaskManager.Instance.AllTasksCompleted)
                {
                    NotifyEveryoneRpc("All Tasks are completed.\nExorcise all monsters to win.");
                }
                else
                {
                    NotifyEveryoneRpc("All Monsters are exorcised.\nComplete all tasks to win.");
                }
            }
        }
        else if(gameState == GameState.GameLost) currentGameState.Value = GameState.GameLost;
    }

    [Rpc(SendTo.Everyone)]
    private void NotifyEveryoneRpc(string msg)
    {
        Debug.Log("[SERVER] Notified all clients a message");
        UIManager.Instance.NotifyMessage(msg);
    }

    /// <summary>Adds a player name to the waiting list.</summary>
    /// <param name="name">Name of the joining player.</param>
    public void PlayerJoined(string name)
    {
        playerWaitingList.Add(name);
    }

    public void PlayerLeft(string name)
    {
        Debug.Log($"[GAME STATE MANAGER]: Removing player {name}");
        PlayerWentOfflineRpc(name);
        playerWaitingList.Remove(name);
    }

    /// <summary>Stops the active host or client session.</summary>
    public void FinishTheGame()
    {
        if(NetworkManager.Singleton.IsHost)
        {
            HostSingleton.Instance.GameManager.Dispose();
        }
        ClientSingleton.Instance.GameManager.Disconnect();
    }

    private void GameOverByPlayersDeath()
    {
        GameFinished(GameState.GameLost);
    }

    private void GameOverByAllPlayersCrippled()
    {
        GameFinished(GameState.GameLost);
    }

    public bool IsPlayerOwner(string name)
    {
        GameObject playerObject = NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;

        if(playerObject.GetComponent<PlayerManager>().PlayerName.Value == name) return true;
        return false;
    }

    public GameObject GetLocalPlayerDetails()
    {
        return NetworkManager.Singleton.LocalClient.PlayerObject.gameObject;
    }

    public void SpectatePlayerState(bool state)
    {
        if(state) spectateCamera.StartSpectating();
        else spectateCamera.StopSpectating();
    }

    [Rpc(SendTo.Server)]
    public void AttackedPlayerRpc(ulong clientID)
    {
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(
            clientID, out Unity.Netcode.NetworkClient client))
            return;

        PlayerManager player =
            client.PlayerObject.GetComponent<PlayerManager>();

        player.PlayerGotAttackedRpc(
            RpcTarget.Single(clientID, RpcTargetUse.Temp)
        );

        currentAlivePlayers.Value -= 1;

        if(currentAlivePlayers.Value <= 0) GameOverByPlayersDeath();

        SendPlayerStateToAllClientsRpc(player.PlayerName.Value.ToString(), false, player.IsCrippled.Value);
        
        Debug.Log($"[SERVER] Player got attacked: {player.PlayerName.Value}");
    }

    [Rpc(SendTo.Server)]
    public void CrippledPlayerRpc(ulong clientID)
    {
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(clientID, out Unity.Netcode.NetworkClient client)) return;

        PlayerManager player = client.PlayerObject.GetComponent<PlayerManager>();

        player.PlayerGotCrippledRpc(RpcTarget.Single(clientID, RpcTargetUse.Temp));

        currentNonCrippledPlayers.Value -= 1;

        // if(currentNonCrippledPlayers.Value <= 0) GameOverByAllPlayersCrippled();

        SendPlayerStateToAllClientsRpc(player.PlayerName.Value.ToString(), player.IsAlive.Value, true);
        
        Debug.Log($"[SERVER] Player got crippled: {player.PlayerName.Value}, Total non crippled: {currentNonCrippledPlayers.Value}");
    }

    [Rpc(SendTo.Server)]
    public void CrippleCurePlayerRpc(ulong clientID)
    {
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(clientID, out Unity.Netcode.NetworkClient client)) return;

        PlayerManager player = client.PlayerObject.GetComponent<PlayerManager>();

        player.PlayerGotCrippleCureRpc(RpcTarget.Single(clientID, RpcTargetUse.Temp));

        currentNonCrippledPlayers.Value += 1;

        SendPlayerStateToAllClientsRpc(player.PlayerName.Value.ToString(), player.IsAlive.Value, false);
        
        Debug.Log($"[SERVER] Player got cured from cripple: {player.PlayerName.Value}, Total non crippled: {currentNonCrippledPlayers.Value}");
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void PlayerGotRevivedRpc(ulong clientID)
    {
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(
            clientID, out Unity.Netcode.NetworkClient client))
            return;

        PlayerManager player =
            client.PlayerObject.GetComponent<PlayerManager>();

        player.PlayerGotRevivedRpc(
            RpcTarget.Single(clientID, RpcTargetUse.Temp)
        );

        currentAlivePlayers.Value += 1;
        
        SendPlayerStateToAllClientsRpc(player.PlayerName.Value.ToString(), true, player.IsCrippled.Value);

        Debug.Log($"[SERVER] Player got revived: {player.PlayerName.Value}");
    }

    [Rpc(SendTo.Everyone)]
    private void SendPlayerStateToAllClientsRpc(string name, bool aliveState, bool crippleState)
    {
        UIManager.Instance.PlayerStateChanged(name, aliveState, crippleState);
    }

    [Rpc(SendTo.Everyone)]
    private void PlayerWentOfflineRpc(string name)
    {
        UIManager.Instance.PlayerWentOffline(name);
    }

    [Rpc(SendTo.Everyone)]
    public void PlayAudioClientRpc(AudioID id, Vector3 position)
    {
        AudioManager.Instance.Play(id, position);
    }

}

/// <summary>States displayed during a multiplayer match.</summary>
public enum GameState
{
    None,
    WaitingForPlayers,
    Playing,
    GameWon,
    GameLost,
    Loading
}
