using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>Shows mobile controls only on mobile platforms.</summary>
public class MobileControlEnabler : MonoBehaviour
{
    [Tooltip("Mobile controls object shown on supported platforms.")]
    [SerializeField] private GameObject mobileControls;

    [SerializeField] private RectTransform moveRectTransform;
    [SerializeField] private RectTransform jumpRectTransform;
    [SerializeField] private RectTransform interactTransform;

    string filePath;

    void Awake()
    {
        filePath = Path.Combine(Application.persistentDataPath, "positions.json");
    }

    /// <summary>Applies the platform-specific mobile control visibility.</summary>
    private void OnEnable()
    {
        #if UNITY_EDITOR
            mobileControls.SetActive(true);
        #else
            mobileControls.SetActive(Application.isMobilePlatform);
        #endif

        CheckPositions();
    }

    private void Start()
    {
        GameStateManager.Instance.currentGameState.OnValueChanged += GameStateChanged;

        CheckPositions();
    }

    public void PlayerStateChanged(bool state)
    {
        if(!Application.isMobilePlatform) return;

        mobileControls.SetActive(state);
    }

    public ControlSaveData LoadPositions()
    {
        if (!File.Exists(filePath))
            return null;

        string json = File.ReadAllText(filePath);

        return JsonUtility.FromJson<ControlSaveData>(json);
    }

    public void PositionsChanged()
    {
        CheckPositions();
    }

    private void CheckPositions()
    {
        if(SceneManager.GetActiveScene().name != "Checker") return;

        ControlSaveData controlSaveData = LoadPositions();

        moveRectTransform.localPosition = controlSaveData.movePosition.ToVector2();
        jumpRectTransform.localPosition = controlSaveData.jumpPosition.ToVector2();
        interactTransform.localPosition = controlSaveData.interactPosition.ToVector2();
    }

    public void InteractButtonState(bool state)
    {
        // state refers to the cripple state. True refers that player is crippled.

        interactTransform.gameObject.SetActive(!state);
    }

    private void GameStateChanged(GameState prev, GameState state)
    {
        if(state == GameState.GameWon)
        {
            mobileControls.SetActive(false);
        }
        else if (state == GameState.GameLost)
        {
            mobileControls.SetActive(false);
        }
        else
        {
            mobileControls.SetActive(true);
        }
    }
}
