using System;
using UnityEngine;
using Unity.Services.LevelPlay;

public class InitializateAd : MonoBehaviour
{
    [SerializeField] private string androidAppKey;
    [SerializeField] private string iosAppKey;

    public event Action OnLevelPlayInitialized;

    private string appKey;

    private void Awake()
    {
#if UNITY_IOS
        appKey = iosAppKey;
#elif UNITY_ANDROID || UNITY_EDITOR
        appKey = androidAppKey;
#endif
    }

    private void Start()
    {
        if (string.IsNullOrEmpty(appKey))
        {
            Debug.LogWarning("AppKey está vacío en InitializateAd.");
            return;
        }

        LevelPlay.OnInitSuccess += HandleInitSuccess;
        LevelPlay.OnInitFailed += HandleInitFailed;

        LevelPlay.Init(appKey);
    }

    private void HandleInitSuccess(LevelPlayConfiguration config)
    {
        Debug.Log("LevelPlay Initialized...");
        OnLevelPlayInitialized?.Invoke();
    }

    private void HandleInitFailed(LevelPlayInitError error)
    {
        Debug.LogError($"LevelPlay Init Failed: {error.ErrorCode} - {error.ErrorMessage}");
    }

    private void OnDestroy()
    {
        LevelPlay.OnInitSuccess -= HandleInitSuccess;
        LevelPlay.OnInitFailed -= HandleInitFailed;
    }
}