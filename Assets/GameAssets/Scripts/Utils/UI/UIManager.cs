using System.Collections.Generic;
using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

/// <summary>Coordinates gameplay panels and task-related UI updates.</summary>
public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("HUD used for gameplay UI.")]
    [SerializeField] private GameHUD gameHUD;
    [Tooltip("Manager used to display assigned tasks.")]
    [SerializeField] private UITaskManager uITaskManager;
    [SerializeField] private TaskPanelUIManager taskPanelUIManager;
    [SerializeField] private MobileControlEnabler mobileControls;
    [SerializeField] private GameObject playerDeadControlPanel;
    [Tooltip("Text used for temporary debug values.")]
    [SerializeField] private TMP_Text debugText;
    [SerializeField] private InGameNotification inGameNotification;
    [SerializeField] private GameEndPanelCreator gameEndPanelCreator;

    [SerializeField] private Transform playerListUIContainer;
    [SerializeField] private PlayerUIListItem playerUIItem;
    [SerializeField] private List<PlayerUIListItem> playerItems;

    [Header("Panels")]
    [Tooltip("Panel shown while waiting for players.")]
    [SerializeField] private GameObject waitingPanel;
    [Tooltip("Panel shown during active gameplay.")]
    [SerializeField] private GameObject playingPanel;
    [Tooltip("Panel shown after the game is won.")]
    [SerializeField] private GameObject gameWonPanel;
    [Tooltip("Panel shown after the game is lost.")]
    [SerializeField] private GameObject gameLostPanel;
    [Tooltip("Panel shown while the game is loading.")]
    [SerializeField] private GameObject loadingPanel;

    private static UIManager instance;
    public static UIManager Instance
    {
        get
        {
            if(instance==null)
            {
                Debug.LogError("UIManager is null");
                return null;
            }
            return instance;
        }
    }

    /// <summary>Registers this object as the active UI manager.</summary>
    public void Awake()
    {
        if(instance!=null && instance!=this) Destroy(gameObject);

        if(instance==null) instance = this;
    }

    /// <summary>Subscribes to task counters and shows the waiting panel.</summary>
    private void Start()
    {
        TaskManager.Instance.completedTaskCount.OnValueChanged += FillCompletedTaskCount;
        TaskManager.Instance.currentTaskCount.OnValueChanged += FillTheTaskBar;

        debugText.gameObject.SetActive(false);
        playerDeadControlPanel.SetActive(false);

        SetPanel(waitingPanel);
    }

    /// <summary>Creates UI entries for the player's assigned tasks.</summary>
    /// <param name="playerTasks">Tasks to display.</param>
    public void InitiatePlayerTasksUI(Dictionary<int, PlayerTask> playerTasks)
    {
        uITaskManager.InitiatePlayerTasks(playerTasks);
        FillTheTaskBar(0,0);
    }

    /// <summary>Marks a task complete in the task UI.</summary>
    /// <param name="taskId">Completed task identifier.</param>
    public void CompleteTask(int taskId)
    {
        uITaskManager.CompleteTask(taskId);
    }

    /// <summary>Refreshes the total task progress bar count.</summary>
    private void FillTheTaskBar(int a, int b)
    {
        uITaskManager.GameTotalTasks(TaskManager.Instance.currentTaskCount.Value);
    }

    /// <summary>Refreshes the completed task progress count.</summary>
    private void FillCompletedTaskCount(int a, int b)
    {
        uITaskManager.CompletedTaskCount(TaskManager.Instance.completedTaskCount.Value);
    }

    /// <summary>Returns the local network player's transform.</summary>
    /// <returns>The local player transform, or null when unavailable.</returns>
    public Transform GetPlayerPosition()
    {
        //GameObject player = GameObject.FindGameObjectWithTag("Player");

        if(NetworkManager.Singleton == null) return null;

        NetworkObject player = NetworkManager.Singleton.SpawnManager.GetLocalPlayerObject();
    
        if(player!=null) return player.transform;

        return null;
    }

    /// <summary>Opens the panel for a selected task.</summary>
    /// <param name="id">Selected task identifier.</param>
    /// <param name="taskType">Selected task type.</param>
    public void InitiateTask(int id, TaskType taskType)
    {
        uITaskManager.StartTaskPanel(id, taskType);
    }

    /// <summary>Displays task-marker debug values.</summary>
    public void DisplayDebugValues(Vector3 a, Vector2 b, Vector2 c, float d)
    {
        if(!debugText.gameObject.activeInHierarchy) debugText.gameObject.SetActive(true);
        debugText.text = $"ObjectToScreen: {a}\nPlayerToScreen: {b}\nPointerPosition: {c}\nAngle: {d}";
    }

    /// <summary>Shows the panel matching the current game state.</summary>
    /// <param name="gameState">State whose panel should be shown.</param>
    public void ShowCurrentPanel(GameState gameState)
    {
        switch(gameState)
        {
            case GameState.WaitingForPlayers:
                SetPanel(waitingPanel);
                break;
            case GameState.Playing:
                SetPanel(playingPanel);
                break;
            case GameState.GameWon:
                SetPanel(gameWonPanel);
                playerDeadControlPanel.SetActive(false);
                gameEndPanelCreator.GameEnded(GameEndState.Won);
                break;
            case GameState.GameLost:
                SetPanel(gameLostPanel);
                playerDeadControlPanel.SetActive(false);
                gameEndPanelCreator.GameEnded(GameEndState.Lost);
                break;
            case GameState.Loading:
                SetPanel(loadingPanel);
                break;
        }
    }

    /// <summary>Activates one panel and disables the other game panels.</summary>
    /// <param name="activePanel">Panel to leave active.</param>
    private void SetPanel(GameObject activePanel)
    {
        waitingPanel.SetActive(activePanel == waitingPanel);
        playingPanel.SetActive(activePanel == playingPanel);
        gameWonPanel.SetActive(activePanel == gameWonPanel);
        gameLostPanel.SetActive(activePanel == gameLostPanel);
        loadingPanel.SetActive(activePanel == loadingPanel);
    }

    public void PlayerStateChange(bool state)
    {
        mobileControls.PlayerStateChanged(state);
        playerDeadControlPanel.SetActive(!state);
        gameHUD.PlayerStateChanged(state);
        if(!state) taskPanelUIManager.CloseCurrentTaskPanel();
    }

    public void FillTheCurrentPlayerList(FixedString64Bytes[] gamePlayers)
    {
        foreach(var player in gamePlayers)
        {
            var item = Instantiate(playerUIItem, playerListUIContainer.transform);
            item.Initialize(player.ToString(), GameStateManager.Instance.IsPlayerOwner(player.ToString()));
            playerItems.Add(item);
        }
    }

    public void PlayerStateChanged(string player, bool aliveState, bool crippleState)
    {
        foreach(var pl in playerItems)
        {
            if(pl.PlayerName == player)
            {
                pl.PlayerStateChanged(aliveState, GameStateManager.Instance.IsPlayerOwner(player), crippleState);
                break;
            }
        }
    }

    public void PlayerWentOffline(string name)
    {
        foreach(var pl in playerItems)
        {
            if(pl.PlayerName == name)
            {
                pl.PlayerWentOffline();
                break;
            }
        }
    }

    public void PlayerLeftNotification(string name)
    {
        Debug.Log("[UI MANAGER] Player left: " + name);
        if(GameStateManager.Instance.GetCurrentGameState() == GameState.Playing)
        {
            gameHUD.PlayeLeft(name);
        }
    }

    public void NotifyMessage(string msg)
    {
        Debug.Log("[UI MANAGER] Notified all clients a message");
        inGameNotification.NotifyInformation(msg);
    }

    public void PlayerCrippleState(bool state)
    {
        mobileControls.InteractButtonState(state);
    }

    public void PlayerDataLoader(FixedString32Bytes playerName, string skinID)
    {
        gameEndPanelCreator.AddPlayerSkin(playerName.ToString(), skinID);
    }
}
