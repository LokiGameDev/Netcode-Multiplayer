using UnityEngine;
using UnityEngine.Advertisements;

public class InterstitialAds : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [SerializeField] private string androidGameId;

    private string adUnitID;

    private void Awake()
    {
        #if UNITY_ANDROID
           adUnitID = androidGameId;
        #elif UNITY_EDITOR
           adUnitID = androidGameId;
        #endif
    }

    public void LoadInterstitialAd()
    {
        Advertisement.Load(adUnitID, this);
        Debug.Log("Loading interstitial ads");
    }

    public void ShowInterstitialAd()
    {
        if(!AdsManager.Instance.CanShowADs) return;
        
        Advertisement.Show(adUnitID, this);
        LoadInterstitialAd();
    }

    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log("Ads loaded successfully");
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.Log("Ads loading failed");
    }

    public void OnUnityAdsShowClick(string placementId)
    {
        
    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        Debug.Log("Ads shown successfully");
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        
    }

    public void OnUnityAdsShowStart(string placementId)
    {
        
    }
}
