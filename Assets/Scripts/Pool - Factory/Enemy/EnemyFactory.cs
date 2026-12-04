using System.Collections.Generic;
using UnityEngine;

public class EnemyFactory : MonoBehaviour
{
    public static EnemyFactory Instance { get; private set; }

    [SerializeField] Enemy[] _enemyPrefabs;

    [SerializeField] int _enemyCount;

    Dictionary<EnemyType, Pool<Enemy>> _enemyPools;

    private static GameObject _enemyEmptyHolder;

    private void Awake()
    {
        Instance = this;

        _enemyEmptyHolder = new GameObject("Enemy Pool");

        _enemyPools = new Dictionary<EnemyType, Pool<Enemy>>();

        foreach (var enemyPrefab in _enemyPrefabs)
        {
            _enemyPools.TryAdd(enemyPrefab.enemyType, new Pool<Enemy>(() => Instantiate(enemyPrefab),
                                                                        (enemy) => enemy.gameObject.SetActive(true),
                                                                        (enemy) => enemy.gameObject.SetActive(false),
                                                                        (enemy) => enemy.transform.SetParent(_enemyEmptyHolder.transform),
                                                                        _enemyCount));
        }
    }

    public Enemy GetObject(EnemyType id)
    {
        _enemyPools.TryGetValue(id, out var pool);
        return pool.GetObject();
    }

    public void ReturnObject(Enemy b, EnemyType id)
    {
        _enemyPools.TryGetValue(id, out var pool);
        pool.ReturnToPool(b);
    }
}
