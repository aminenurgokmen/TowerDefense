using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class AdManager : MonoBehaviour
{
    public static AdManager instance;

#if UNITY_ANDROID
    // Test ID - Yayına çıkarken gerçek ID ile değiştir: ca-app-pub-6360442522395131/8938061135
    private const string INTERSTITIAL_AD_UNIT_ID = "ca-app-pub-3940256099942544/1033173712";
#else
    private const string INTERSTITIAL_AD_UNIT_ID = "ca-app-pub-3940256099942544/1033173712";
#endif

    private InterstitialAd _interstitialAd;
    private Action _onAdClosedCallback;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("AdMob SDK initialized.");
            LoadInterstitialAd();
        });
    }

    public void LoadInterstitialAd()
    {
        if (_interstitialAd != null)
        {
            _interstitialAd.Destroy();
            _interstitialAd = null;
        }

        var adRequest = new AdRequest();

        InterstitialAd.Load(INTERSTITIAL_AD_UNIT_ID, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                Debug.LogError("Interstitial ad failed to load: " + error);
                return;
            }

            Debug.Log("Interstitial ad loaded.");
            _interstitialAd = ad;
            RegisterEventHandlers(_interstitialAd);
        });
    }

    public void ShowInterstitialAd(Action onAdClosed = null)
    {
        _onAdClosedCallback = onAdClosed;

        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            _interstitialAd.Show();
        }
        else
        {
            Debug.Log("Interstitial ad not ready, skipping.");
            _onAdClosedCallback?.Invoke();
            _onAdClosedCallback = null;
            LoadInterstitialAd();
        }
    }

    private void RegisterEventHandlers(InterstitialAd ad)
    {
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad closed.");
            _onAdClosedCallback?.Invoke();
            _onAdClosedCallback = null;
            LoadInterstitialAd();
        };

        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to show: " + error);
            _onAdClosedCallback?.Invoke();
            _onAdClosedCallback = null;
            LoadInterstitialAd();
        };
    }
}
