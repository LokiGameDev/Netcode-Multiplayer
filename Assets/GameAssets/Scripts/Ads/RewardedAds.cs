using UnityEngine;
using UnityEngine.Advertisements;

public class RewardedAds : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [SerializeField] private string androidGameId;

    private string adUnitID;

    public bool isLoaded { get; private set; } = false;

    private void Awake()
    {
        #if UNITY_ANDROID
           adUnitID = androidGameId;
        #elif UNITY_EDITOR
           adUnitID = androidGameId;
        #endif
    }

    public void LoadRewardAd()
    {
        Advertisement.Load(adUnitID, this);
    }

    public void ShowRewardAd()
    {
        if(!AdsManager.Instance.CanShowADs)
        {
            GameManager.Instance.ShowNotification("Not available yet!");
            return;
        }

        Advertisement.Show(adUnitID, this);
        LoadRewardAd();
    }

    public void OnUnityAdsAdLoaded(string placementId)
    {
        Debug.Log("[REWARD AD] Ads loaded successfully");
        isLoaded = true;
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.Log("[REWARD AD] Ads loading failed");
    }

    public void OnUnityAdsShowClick(string placementId)
    {
        
    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        Debug.Log("[REWARD AD] Ad fully completed");

        if((placementId == adUnitID) && showCompletionState.Equals(UnityAdsShowCompletionState.COMPLETED))
        {
            GameManager.Instance?.RewardedAdCompleted();
        }
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        
    }

    public void OnUnityAdsShowStart(string placementId)
    {
        Debug.Log("[REWARD AD] Ads started playing");
    }
}