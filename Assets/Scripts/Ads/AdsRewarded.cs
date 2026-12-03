using UnityEngine;
using Unity.Services.LevelPlay;

public class AdsRewarded : MonoBehaviour
{
    public static AdsRewarded Instance { get; private set; }

    [SerializeField] private string androidAdUnitId;
    [SerializeField] private string iosAdUnitId;

    private LevelPlayRewardedAd rewardedAd;
    private string adUnitId;
    private bool rewardGrantedThisShow;
    private bool isAdShowing;

    public bool IsAdShowing => isAdShowing;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

#if UNITY_IOS
        adUnitId = iosAdUnitId;
#elif UNITY_ANDROID || UNITY_EDITOR
        adUnitId = androidAdUnitId;
#endif

        if (string.IsNullOrEmpty(adUnitId))
        {
            Debug.LogWarning("AdUnitId está vacío en AdsRewarded.");
            return;
        }

        rewardedAd = new LevelPlayRewardedAd(adUnitId);

        rewardedAd.OnAdLoaded += OnAdLoaded;
        rewardedAd.OnAdLoadFailed += OnAdLoadFailed;
        rewardedAd.OnAdDisplayed += OnAdDisplayed;
        rewardedAd.OnAdDisplayFailed += OnAdDisplayFailed;
        rewardedAd.OnAdRewarded += OnAdRewarded;
        rewardedAd.OnAdClosed += OnAdClosed;
    }

    public void LoadRewardedAd()
    {
        if (rewardedAd == null) return;
        rewardedAd.LoadAd();
    }

    public void ShowRewardedAd()
    {
        if (rewardedAd == null || !rewardedAd.IsAdReady())
        {
            Debug.LogWarning("Rewarded Ad no está listo todavía.");
            LoadRewardedAd();
            return;
        }

        rewardGrantedThisShow = false;
        rewardedAd.ShowAd();
    }

    private void RestoreTimeScaleAfterAd()
    {
        isAdShowing = false;

        bool isPlaying = GameManager.instance != null &&
                         GameManager.instance.GetCurrentState() == GameManager.GameState.Playing;

        Time.timeScale = isPlaying ? 1f : 0f;
    }

    private void OnAdLoaded(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Rewarded Ad Loaded");
    }

    private void OnAdLoadFailed(LevelPlayAdError error)
    {
        Debug.LogError($"Failed To Load Ad: {error.ErrorCode} - {error.ErrorMessage}");
    }

    private void OnAdDisplayed(LevelPlayAdInfo adInfo)
    {
        isAdShowing = true;
        Time.timeScale = 1f;
        Debug.Log("Ad Displayed - TimeScale = " + Time.timeScale);
    }

    private void OnAdDisplayFailed(LevelPlayAdInfo adInfo, LevelPlayAdError error)
    {
        Debug.LogError($"Show Ad Failed: {error.ErrorCode} - {error.ErrorMessage}");
        RestoreTimeScaleAfterAd();
        LoadRewardedAd();
    }

    private void OnAdRewarded(LevelPlayAdInfo adInfo, LevelPlayReward reward)
    {
        if (rewardGrantedThisShow) return;
        rewardGrantedThisShow = true;

        PlayerCollector collector = FindAnyObjectByType<PlayerCollector>();

        if (collector == null)
        {
            Debug.LogWarning("No se encontró PlayerCollector.");
            return;
        }

        float multiplier = Random.Range(1.3f, 2.3f);
        float currentCoins = collector.LastRunCoins;
        float bonusCoins = currentCoins * (multiplier - 1f);

        EventManager.RaiseCoinsChanged(
            SaveManager.LastLoadedGameData.coins + bonusCoins);

        Debug.Log($"Reward obtenido. Monedas: {currentCoins} | " +
                  $"Multiplicador: x{multiplier:F2} | " +
                  $"Bonus: {bonusCoins:F0}");
    }

    private void OnAdClosed(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Ad Closed");
        RestoreTimeScaleAfterAd();
        LoadRewardedAd();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (rewardedAd == null) return;

        rewardedAd.OnAdLoaded -= OnAdLoaded;
        rewardedAd.OnAdLoadFailed -= OnAdLoadFailed;
        rewardedAd.OnAdDisplayed -= OnAdDisplayed;
        rewardedAd.OnAdDisplayFailed -= OnAdDisplayFailed;
        rewardedAd.OnAdRewarded -= OnAdRewarded;
        rewardedAd.OnAdClosed -= OnAdClosed;
        rewardedAd.Dispose();
    }
}

