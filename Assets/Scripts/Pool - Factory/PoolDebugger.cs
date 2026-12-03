using UnityEngine;
using UnityEngine.InputSystem;

public class PoolDebugger : MonoBehaviour
{
    [SerializeField] PoolType _poolType;

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            var obj = BulletFactory.Instance.GetObject(_poolType);

            var randomPosition = new Vector3(Random.Range(-5,6), 0, Random.Range(-5,6));

            obj.transform.position = randomPosition;
        }
    }
}
