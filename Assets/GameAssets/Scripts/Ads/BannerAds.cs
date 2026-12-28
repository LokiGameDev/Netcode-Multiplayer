using System;
using UnityEngine;
using UnityEngine.Advertisements;

public class BannerAds : MonoBehaviour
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

        Advertisement.Banner.SetPosition(BannerPosition.BOTTOM_CENTER);
    }

    public void LoadBannerAd()
    {
        BannerLoadOptions bannerOptions = new BannerLoadOptions
        {
            loadCallback = BannerLoaded,
            errorCallback = BannerLoadedError
        };

        Advertisement.Banner.Load(adUnitID, bannerOptions);
    }

    private void BannerLoadedError(string message)
    {
        
    }

    private void BannerLoaded()
    {
        Debug.Log("[AD SYSTEM] Banner ads Loaded successfully");
    }

    public void ShowBannerAd()
    {
        if(!AdsManager.Instance.CanShowADs) return;
        
        BannerOptions options = new BannerOptions
        {
            showCallback = BannerShown,
            clickCallback = BannerClicked,
            hideCallback = BannerHide
        };

        Advertisement.Banner.Show(adUnitID, options);
    }

    public void HideBannerAd()
    {
        Advertisement.Banner.Hide();
    }

    private void BannerHide() {    }

    private void BannerClicked() {    }

    private void BannerShown() {    }
}
