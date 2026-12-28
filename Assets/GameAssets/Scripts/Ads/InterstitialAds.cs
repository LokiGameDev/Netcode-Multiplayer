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
    }

    public void ShowInterstitialAd()
    {
        if(!AdsManager.Instance.CanShowADs) return;
        
        Advertisement.Show(adUnitID, this);
        LoadInterstitialAd();
    }

    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log("[AD SYSTEM] Ads loaded successfully");
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.Log("[AD SYSTEM] Ads loading failed");
    }

    public void OnUnityAdsShowClick(string placementId)
    {
        
    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        // To do : What to do with the shown ads
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        
    }

    public void OnUnityAdsShowStart(string placementId)
    {
        
    }
}
