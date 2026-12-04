using UnityEngine;
using Unity.RemoteConfig;
using Unity.Services.RemoteConfig;

public class Coin : Object
{
    [SerializeField] int minValue = 1;
    [SerializeField] int maxValue = 10;

    private float _coinMultiplier;

    private int value;

    private void Awake()
    {
        
    }

    private void Update()
    {
        if (this.gameObject.activeSelf)
        {
            minValue = RemoteConfigManager.Instance.coinMinValue;
            maxValue = RemoteConfigManager.Instance.coinMaxValue;

            if (RemoteConfigManager.Instance.isDoubleCoinDay) _coinMultiplier = 2;
            else _coinMultiplier = 1;

            value = Random.Range(minValue, maxValue + 1);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        var collector = other.GetComponentInParent<PlayerCollector>();
        if (collector == null) collector = other.gameObject.AddComponent<PlayerCollector>();
        collector.AddCoins(value * _coinMultiplier);

        ObjectFactory.Instance.ReturnObject(this, objectType);
    }
}
