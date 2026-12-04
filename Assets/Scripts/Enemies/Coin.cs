using UnityEngine;
using Unity.RemoteConfig;
using Unity.Services.RemoteConfig;

public class Coin : Object
{
    [SerializeField] int minValue = 1;
    [SerializeField] int maxValue = 10;   

    private int value;

    private void Awake()
    {
        minValue = RemoteConfigManager.Instance.coinMinValue;
        maxValue = RemoteConfigManager.Instance.coinMaxValue;
    }

    private void Update()
    {
        if (this.gameObject.activeSelf)
        {
            value = Random.Range(minValue, maxValue + 1);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        var collector = other.GetComponentInParent<PlayerCollector>();
        if (collector == null) collector = other.gameObject.AddComponent<PlayerCollector>();
        collector.AddCoins(value);

        ObjectFactory.Instance.ReturnObject(this, objectType);
    }
}
