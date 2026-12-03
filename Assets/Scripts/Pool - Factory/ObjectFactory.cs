using System.Collections.Generic;
using UnityEngine;

public class ObjectFactory : MonoBehaviour
{
    public static ObjectFactory Instance { get; private set; }

    [SerializeField] Object[] _objectPrefabs;

    [SerializeField] int _objectCount;

    Dictionary<ObjectType, Pool<Object>> _objectPools;

    private static GameObject _objectEmptyHolder;

    private void Awake()
    {
        Instance = this;

        _objectEmptyHolder = new GameObject("Object Pool");

        _objectPools = new Dictionary<ObjectType, Pool<Object>>();

        foreach (var objPrefab in _objectPrefabs)
        {
            _objectPools.TryAdd(objPrefab.objectType, new Pool<Object>(() => Instantiate(objPrefab),
                                                                        (obj) => obj.gameObject.SetActive(true),
                                                                        (obj) => obj.gameObject.SetActive(false),
                                                                        (obj) => obj.transform.SetParent(_objectEmptyHolder.transform),
                                                                        _objectCount));
        }
    }

    public Object GetObject(ObjectType id)
    {
        _objectPools.TryGetValue(id, out var pool);
        return pool.GetObject();
    }

    public void ReturnObject(Object b, ObjectType id)
    {
        _objectPools.TryGetValue(id, out var pool);
        pool.ReturnToPool(b);
    }
}
