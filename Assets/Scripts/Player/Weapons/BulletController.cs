using System.Collections;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] protected LayerMask _colliderLayer;
    public BulletType bulletType;
    [SerializeField] protected float _maxLifetime;
    [SerializeField] protected Transform _target;
    [SerializeField] protected float _hitRange;
    [SerializeField] protected GameObject impactEffectPrefab;

    protected float _speed;
    protected float _damage;
    protected Vector3 _direction;

    protected bool _canMove;

    protected bool IsGameplayBlocked()
    {
        bool adShowing = AdsRewarded.Instance != null && AdsRewarded.Instance.IsAdShowing;
        bool notPlaying = GameManager.instance != null &&
                          GameManager.instance.GetCurrentState() != GameManager.GameState.Playing;

        return adShowing || notPlaying;
    }

    protected virtual void StartSetup()
    {
        StartCoroutine(Shoot(_direction, _speed, _maxLifetime));
    }

    protected virtual void OnDisable()
    {
        DisableSetup();
    }

    protected virtual void Update()
    {
        if (IsGameplayBlocked())
            return;

        if (_canMove)
        {
            StartSetup();
            _canMove = false;
        }

        Collider[] colliderArray = Physics.OverlapSphere(transform.position, _hitRange, _colliderLayer);

        var currentTarget = GetClosestEnemy(colliderArray);

        if (currentTarget != null)
        {
            if (currentTarget.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.TakeDamage(_damage);
            }

            if (currentTarget.TryGetComponent<Boss>(out Boss boss))
            {
                boss.TakeDamage(_damage);
            }

            if (impactEffectPrefab != null)
            {
                CollisionEffect();
            }

            BulletFactory.Instance.ReturnObject(this, bulletType);
        }
    }

    protected Collider GetClosestEnemy(Collider[] enemies)
    {
        Vector3 currentPosition = transform.position;
        Collider bestTarget = null;
        float closestDistanceSqr = Mathf.Infinity;

        foreach (Collider potentialTarget in enemies)
        {
            Vector3 directionToTarget = potentialTarget.transform.position - currentPosition;
            float directionToTargetSqr = directionToTarget.sqrMagnitude;
            if (directionToTargetSqr < closestDistanceSqr)
            {
                closestDistanceSqr = directionToTargetSqr;
                bestTarget = potentialTarget;
            }
        }

        return bestTarget;
    }

    protected virtual IEnumerator Shoot(Vector3 dir, float speed, float time)
    {
        float t = 0;

        Debug.Log("Hola");

        while (t < time)
        {
            if (!IsGameplayBlocked())
            {
                transform.position += dir.normalized * speed * Time.deltaTime;
                t += Time.deltaTime;
            }

            yield return null;
        }

        BulletFactory.Instance.ReturnObject(this, bulletType);
        yield return null;
    }

    protected virtual void CollisionEffect()
    {
        Object orb = ObjectFactory.Instance.GetObject(impactEffectPrefab.GetComponent<Object>().objectType);
        orb.transform.SetPositionAndRotation(transform.position, Quaternion.identity);
    }

    protected virtual void DisableSetup()
    {
        StopAllCoroutines();
        _speed = 0f;
        _damage = 0f;
        _direction = Vector3.zero;
        _target = null;
        _canMove = false;
    }

    public void SetupStats(GunController gc)
    {
        _speed = gc.speed;
        _damage = gc.CurrentDamage;

        Debug.Log("Velocidad del spawner: " + gc.speed);
        Debug.Log("Velocidad de la bala: " + _speed);
    }

    public void SetupDirection(Vector3 dir)
    {
        _direction = dir;

        transform.forward = dir;
    }

    public void SetupTarget(Transform target)
    {
        _target = target;
        _canMove = true;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blanchedAlmond;
        Gizmos.DrawSphere(transform.position, _hitRange);
    }
}
