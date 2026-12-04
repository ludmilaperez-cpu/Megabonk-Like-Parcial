using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.RemoteConfig;
using UnityEngine;

public class RemoteConfigManager : MonoBehaviour
{
    public static RemoteConfigManager Instance { get; private set; }
    public struct userAttributes { }
    public struct appAttributes { }

    public float baseMaxHealth;
    public int coinMinValue, coinMaxValue;
    public int experienceValue;
    public int maxStamina; // A
    public int staminaCost; // A
    public bool unlockSkinByDefault; // A

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    async Task InitializeRemoteConfigAsync()
    {
        await UnityServices.InitializeAsync();

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    async Task Start()
    {
        if (Utilities.CheckForInternetConnection())
        {
            await InitializeRemoteConfigAsync();
        }

        RemoteConfigService.Instance.FetchCompleted += ApplyRemoteSettings;
        RemoteConfigService.Instance.FetchConfigs(new userAttributes(), new appAttributes());
    }

    void ApplyRemoteSettings(ConfigResponse configResponse)
    {
        Debug.Log("RemoteConfigService.Instance.appConfig fetched: " + RemoteConfigService.Instance.appConfig.config.ToString());

        baseMaxHealth = RemoteConfigService.Instance.appConfig.GetFloat("baseMaxHealth", 100);
        coinMinValue = RemoteConfigService.Instance.appConfig.GetInt("coinMinValue", 1);
        coinMaxValue = RemoteConfigService.Instance.appConfig.GetInt("coinMaxValue", 10);
        experienceValue = RemoteConfigService.Instance.appConfig.GetInt("experienceValue", 30);
        maxStamina = RemoteConfigService.Instance.appConfig.GetInt("maxStamina", 70);
        staminaCost = RemoteConfigService.Instance.appConfig.GetInt("staminaCost", 13);
        unlockSkinByDefault = RemoteConfigService.Instance.appConfig.GetBool("unlockSkinByDefault", false);
    }
}
