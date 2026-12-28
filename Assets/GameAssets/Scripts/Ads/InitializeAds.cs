using UnityEngine;
using UnityEngine.Advertisements;

public class InitializeAds : MonoBehaviour, IUnityAdsInitializationListener
{
    [SerializeField] private string androidGameId;
    [SerializeField] private bool isTesting;

    private string gameID;

    private void Awake()
    {
        #if UNITY_ANDROID
            gameID = androidGameId;
        #elif UNITY_EDITOR
            gameID = androidGameId;
        #endif

        if(!Advertisement.isInitialized && Advertisement.isSupported)
        {
            Advertisement.Initialize(gameID, isTesting, this);
        }
    }

    public void OnInitializationComplete()
    {
        Debug.Log("[AD SYSTEM] Initialized ADs successfully");
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log("[AD SYSTEM] Initialization of ADs failed");
    }

}
