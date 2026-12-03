using System.Collections.Generic;
using UnityEngine;

public class BulletFactory : MonoBehaviour
{
    public static BulletFactory Instance { get; private set; }

    [SerializeField] BulletController[] _bulletPrefabs;

    [SerializeField] int _bulletCount;

    Dictionary<BulletType, Pool<BulletController>> _objectPools;

    private static GameObject _bulletEmptyHolder;

    private void Awake()
    {
        Instance = this;

        _bulletEmptyHolder = new GameObject("Bullet Pool");

        _objectPools = new Dictionary<BulletType, Pool<BulletController>>();

        foreach (var bPrefab in _bulletPrefabs)
        {
            _objectPools.TryAdd(bPrefab.bulletType, new Pool<BulletController>(() => Instantiate(bPrefab),
                                                                                (bullet) => bullet.gameObject.SetActive(true),
                                                                                (bullet) => bullet.gameObject.SetActive(false),
                                                                                (bullet) => bullet.transform.SetParent(_bulletEmptyHolder.transform),
                                                                                _bulletCount));
        }
    }

    public BulletController GetObject(BulletType id)
    {
        _objectPools.TryGetValue(id, out var pool);
        return pool.GetObject();
    }

    public void ReturnObject(BulletController b, BulletType id)
    {
        _objectPools.TryGetValue(id, out var pool);
        pool.ReturnToPool(b);
    }
}
