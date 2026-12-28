using System;
using System.Collections;
using TMPro;
using Unity.Cinemachine;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Synchronizes the player's display name and skin.</summary>
public class PlayerManager : NetworkBehaviour
{
    [Header("Player Identity")]
    [Tooltip("Text displaying the player's name.")]
    [SerializeField] private TMP_Text playerNameText;
    [Tooltip("Applies the player's selected skin.")]
    [SerializeField] private PlayerSkinManager playerSkinManager;
    [SerializeField] private PlayerAnimationManager playerAnimationManager;
    [SerializeField] private PlayerInteractor playerInteractor;
    [SerializeField] private Rigidbody playerRigidBody;
    [SerializeField] private Collider playerCollider;
    [SerializeField] private PlayerReviver playerReviver;
    [SerializeField] private GameObject footCircleEffect;
    [SerializeField] private CinemachineBasicMultiChannelPerlin cameraNoise;
    [SerializeField] private GameObject playerDeadEffect;
    [SerializeField] private GameObject playerRevivedEffect;

    [SerializeField] private float cameraShakeValueAttack = 5;
    [SerializeField] private Color ownerFootColor = new Color32(0,0,0,25);
    [SerializeField] private Color otherFootColor = new Color32(0,0,0,25);

    public NetworkVariable<bool> IsAlive = new(
        true,
        readPerm: NetworkVariableReadPermission.Everyone,
        writePerm: NetworkVariableWritePermission.Owner
    );

    public NetworkVariable<bool> IsCrippled = new(
        false,
        readPerm: NetworkVariableReadPermission.Everyone,
        writePerm: NetworkVariableWritePermission.Owner
    );

    public NetworkVariable<FixedString32Bytes> PlayerName = new();

    private string skinID;

    /// <summary>Loads the owner's profile data and subscribes to name changes.</summary>
    public override void OnNetworkSpawn()
    {
        PlayerName.OnValueChanged += PlayerNameChanged;
        IsAlive.OnValueChanged += PlayerStateChanged;
        
        if(IsOwner)
        {
            IsAlive.Value = true;
        }

        if(IsServer)
        {
            UserData data = HostSingleton.Instance.GameManager.NetworkServer.GetUserDataByClientId(OwnerClientId);
            PlayerName.Value = data.userName;
            playerNameText.text = PlayerName.Value.ToString();
            skinID = data.skinID;
            playerSkinManager.Initialize(data.skinID);
        }

        PlayerNameChanged(PlayerName.Value, PlayerName.Value);
    }

    /// <summary>Unsubscribes from synchronized name changes.</summary>
    public override void OnNetworkDespawn()
    {
        PlayerName.OnValueChanged -= PlayerNameChanged;
        IsAlive.OnValueChanged -= PlayerStateChanged;
    }

    private void Start()
    {
        playerNameText.gameObject.SetActive(IsAlive.Value);
        playerReviver.InteractStateChange(!IsAlive.Value);
        footCircleEffect.GetComponent<Image>().color = IsOwner ? ownerFootColor : otherFootColor;

        if(IsServer)
        {
            Debug.Log($"[SERVER] Sending details for end panel {PlayerName.Value},{skinID}");

            GameStateManager.Instance.SendPlayerDataToEveryoneRpc(PlayerName.Value, skinID);
        }
    }

    [Rpc(SendTo.SpecifiedInParams)]
    public void PlayerGotAttackedRpc(RpcParams rpcParams = default)
    {
        if(!IsAlive.Value) return;

        StartCoroutine(CameraAttackShakeEffect());
        playerNameText.gameObject.SetActive(false);
        IsAlive.Value = false;
        playerAnimationManager.PlayerStateChange(PlayerState.Dead);

        AchievementManager.Instance.Unlock("FIRST_DEATH");
    }

    [Rpc(SendTo.SpecifiedInParams)]
    public void PlayerGotCrippledRpc(RpcParams rpcParams = default)
    {
        if(IsCrippled.Value) return;

        IsCrippled.Value = true;

        StartCoroutine(CameraAttackShakeEffect());

        UIManager.Instance.PlayerCrippleState(true);
    }

    [Rpc(SendTo.SpecifiedInParams)]
    public void PlayerGotCrippleCureRpc(RpcParams rpcParams = default)
    {
        if(!IsCrippled.Value) return;

        IsCrippled.Value = false;

        UIManager.Instance.PlayerCrippleState(false);
    }

    [Rpc(SendTo.SpecifiedInParams)]
    public void PlayerGotRevivedRpc(RpcParams rpcParams = default)
    {
        if(IsAlive.Value) return;

        playerNameText.gameObject.SetActive(true);
        IsAlive.Value = true;
        playerAnimationManager.PlayerStateChange(PlayerState.Idle);

        AchievementManager.Instance.Unlock("FIRST_RESPAWN");
    }

    private void PlayerStateChanged(bool previousValue, bool newValue)
    {
        playerNameText.gameObject.SetActive(IsAlive.Value);
        playerReviver.InteractStateChange(!IsAlive.Value);
        playerCollider.isTrigger = !IsAlive.Value;
        footCircleEffect.SetActive(IsAlive.Value);
        
        if(IsOwner)
        {
            playerRigidBody.isKinematic = !IsAlive.Value;
            if(!playerRigidBody.isKinematic) playerRigidBody.linearVelocity = new Vector3(0, 0, 0);

            if(UIManager.Instance!=null) UIManager.Instance?.PlayerStateChange(IsAlive.Value);
            if(GameStateManager.Instance!=null) GameStateManager.Instance.SpectatePlayerState(!IsAlive.Value);
            
        }
        
        playerDeadEffect.SetActive(!IsAlive.Value);
        playerRevivedEffect.SetActive(IsAlive.Value);
    }

    public void PlayerGotRevived()
    {
        GameStateManager.Instance.PlayerGotRevivedRpc(GetComponent<NetworkObject>().OwnerClientId);
    }

    /// <summary>Updates the displayed player name.</summary>
    private void PlayerNameChanged(FixedString32Bytes a, FixedString32Bytes b)
    {
        playerNameText.text = PlayerName.Value.ToString();
    }

    private IEnumerator CameraAttackShakeEffect()
    {
        cameraNoise.AmplitudeGain = cameraShakeValueAttack;
        yield return new WaitForSeconds(0.25f);
        cameraNoise.AmplitudeGain = 0;
    }
}
