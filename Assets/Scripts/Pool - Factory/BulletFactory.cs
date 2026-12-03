using System.Collections.Generic;
using UnityEngine;

public class BulletFactory : MonoBehaviour
{
    public static BulletFactory Instance { get; private set; }

    [SerializeField] BulletController[] _bulletPrefabs;

    [SerializeField] int _bulletCount;

    Dictionary<PoolType, Pool<BulletController>> _objectPools;

    private void Awake()
    {
        Instance = this;

        _objectPools = new Dictionary<PoolType, Pool<BulletController>>();

        foreach (var bPrefab in _bulletPrefabs)
        {
            _objectPools.TryAdd(bPrefab.bulletType, new Pool<BulletController>(() => Instantiate(bPrefab),
                                                                                (bullet) => bullet.gameObject.SetActive(true),
                                                                                (bullet) => bullet.gameObject.SetActive(false),
                                                                                _bulletCount));
        }
    }

    public BulletController GetObject(PoolType id)
    {
        _objectPools.TryGetValue(id, out var pool);
        return pool.GetObject();
    }

    public void ReturnObject(BulletController b, PoolType id)
    {
        _objectPools.TryGetValue(id, out var pool);
        pool.ReturnToPool(b);
    }

}
