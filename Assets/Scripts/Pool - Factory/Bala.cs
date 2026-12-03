using UnityEngine;

public class Bala : MonoBehaviour
{
    [SerializeField] float _lifeTime;

    float _currentLife;

    private void OnEnable()
    {
        _currentLife = _lifeTime;
    }

    private void Update()
    {
        _currentLife -= Time.deltaTime;

        if (_currentLife < 0)
        {
            Release();
        }
    }

    void Release()
    {
        //BulletFactory.Instance.ReturnObject(this);
    }

}
