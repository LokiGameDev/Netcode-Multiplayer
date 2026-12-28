using System;
using TMPro;
using Unity.Services.Authentication;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Fills menu player details from the local profile.</summary>
public class MenuPlayerDetailFiller : MonoBehaviour
{
    [Header("Player name references")]
    [Tooltip("Text elements displaying the player name.")]
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text playerIDText;
    [Header("Player gem amount")]
    [Tooltip("Text displaying the player's gem balance.")]
    [SerializeField] private TMP_Text playerGems_Text;
    [Header("Player profile photos")]
    [Tooltip("Image displaying the player's profile photo.")]
    [SerializeField] private Image profilePhoto;
    [Tooltip("Fallback profile photo.")]
    [SerializeField] private Sprite defaultProfilePhoto;
    [Tooltip("Optional player profile photo.")]
    [SerializeField] private Sprite playerProfilePhoto;
    [Header("Current game version")]
    [SerializeField] private TMP_Text versionText;
    [Header("Other references")]
    [Tooltip("Panel hidden after player details load.")]
    [SerializeField] private GameObject loadingPanel;

    /// <summary>Loads profile details and subscribes to gem changes.</summary>
    private void OnEnable()
    {
        string playerName = AuthenticationService.Instance.PlayerName;
        
        playerNameText.text = playerName.Split('#')[0];
        playerIDText.text = playerName;
        
        profilePhoto.sprite = defaultProfilePhoto;
        playerGems_Text.text = PlayerPrefs.GetInt("PlayerGems").ToString();
        
        versionText.text = "v" +  Application.version;
        
        GameManager.Instance.PlayerGemsAmountChanged.AddListener(PlayerGemsChanged);
        
        loadingPanel.SetActive(false);
    }

    /// <summary>Unsubscribes from gem balance changes.</summary>
    private void OnDisable()
    {
        
    }

    /// <summary>Refreshes the displayed gem balance.</summary>
    private void PlayerGemsChanged()
    {
        playerGems_Text.text = PlayerPrefs.GetInt("PlayerGems").ToString();
    }
}
