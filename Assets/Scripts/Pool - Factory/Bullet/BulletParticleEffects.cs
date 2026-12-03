using UnityEngine;

public class BulletParticleEffects : Object
{
    [SerializeField] float _maxLifetime;
    float _currentLifetime;

    private void OnEnable()
    {
        StartSetup();
    }

    private void StartSetup()
    {
        _currentLifetime = _maxLifetime;
    }

    private void Update()
    {
        if (_currentLifetime > 0)
        {
            _currentLifetime -= Time.deltaTime;
        }
        else
        {
            ObjectFactory.Instance.ReturnObject(this, objectType);
        }
    }
}
