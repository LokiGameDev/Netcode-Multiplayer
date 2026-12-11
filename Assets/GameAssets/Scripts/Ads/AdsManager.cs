using System.Collections;
using UnityEngine;

public class AdsManager : MonoBehaviour
{
    [SerializeField] private InterstitialAds interstitialAds;
    [SerializeField] private RewardedAds rewardedAds;
    [SerializeField] private BannerAds bannerAds;

    [SerializeField] private bool ShouldBuildWithADs = true;
    public bool CanShowADs { get => ShouldBuildWithADs; }

    private static AdsManager instance;
    public static AdsManager Instance
    {
        get
        {
            if(instance == null)
            {
                Debug.LogError("Ads Manager is null");
            }
            return instance;
        }
    }

    private void Awake()
    {
        if(instance != null && instance!=this) Destroy(this);

        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
    }

    private void Start()
    {
        StartCoroutine(LoadAds());
    }

    private IEnumerator LoadAds()
    {
        yield return new WaitForSeconds(3);
        interstitialAds.LoadInterstitialAd();
        rewardedAds.LoadRewardAd();
        bannerAds.LoadBannerAd();

        if(!ShouldBuildWithADs)
        {
            HideBannerAd();
        }
    }

    public void ShowBannerAd()
    {
        bannerAds.ShowBannerAd();
    }

    public void HideBannerAd()
    {
        bannerAds.HideBannerAd();
    }

    public void ShowRewardedAd()
    {
        rewardedAds.ShowRewardAd();
    }

    public bool IsRewardedAdReady()
    {
        return rewardedAds.isLoaded;
    }
}
