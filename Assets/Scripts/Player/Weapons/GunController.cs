using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GunController : WeaponController
{
    public bool quantityUpdated;
    [SerializeField] TargettingSystem _targettingSystem;
    [SerializeField] PlayerController _playerController;

    [SerializeField] BulletType _bulletType;

    // Tipo de bala que dispara. Lo setea PlayerSkinLoader segun el personaje elegido en la store
    public BulletType BulletType { get => _bulletType; set => _bulletType = value; }

    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _shootClip;
    [SerializeField] private bool _randomizePitch = true;
    [SerializeField] private Vector2 _pitchRange = new Vector2(0.94f, 1.08f);

    protected override void Start()
    {
        base.Start();

        _playerController.OnModifyStats += QuantityUpdate;

        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();

        if (_audioSource != null)
            _audioSource.playOnAwake = false;
        // Si el arma viene de un prefab (arma del personaje) busca sus referencias en el Player
        if (_playerController == null) _playerController = GetComponentInParent<PlayerController>();
        if (_targettingSystem == null && _playerController != null) _targettingSystem = _playerController.GetComponentInChildren<TargettingSystem>();

        if (quantity > 1)
        {
            QuantityUpdate();
            Debug.Log("El player empezó con " + quantity + " de cantidad");
        }
    }

    protected override void Update()
    {
        currentCooldown -= Time.deltaTime;

        if (currentCooldown <= 0 && _targettingSystem.target != null)
        {
            Attack();
            Shoot(currentSpawnInterval, quantity);
        }
    }

    // Daño del arma multiplicado por las mejoras de daño del player (store y cartas)
    public float CurrentDamage => _playerController != null ? damage * _playerController.DamageMultiplier : damage;

    // Velocidad de ataque del player: acorta el cooldown entre disparos
    protected override void Attack()
    {
        base.Attack();
        if (_playerController != null && _playerController.AttackSpeed > 0f)
            currentCooldown = cooldown / _playerController.AttackSpeed;
    }

    protected void LateUpdate()
    {
        transform.rotation = Quaternion.identity;
    }

    IEnumerator MultipleShooting(float time, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            SpawnBullet();

            yield return new WaitForSeconds(time);
        }
    }

    protected void Shoot(float time, int amount)
    {
        if (amount > 1)
        {
            StartCoroutine(MultipleShooting(time, amount));
        }
        else
        {
            SpawnBullet();
        }
    }

    private void QuantityUpdate()
    {
        currentSpawnInterval = spawnInterval / quantity;
        Debug.Log("El intervalo de spawn es " + currentSpawnInterval);
        quantityUpdated = false;
    }

    private void SpawnBullet()
    {
        BulletController bullet = BulletFactory.Instance.GetObject(_bulletType);

        bullet.transform.SetPositionAndRotation(this.transform.position, Quaternion.identity);
        bullet.SetupStats(this);

        PlayShootSound();

        if (_targettingSystem.target != null)
        {
            Vector3 dir = transform.rotation * (_targettingSystem.target.position - transform.position);

            bullet.SetupDirection(dir);

            if (_targettingSystem.target != null)
            {
                bullet.SetupTarget(_targettingSystem.target);
            }
        }
    }

    private void PlayShootSound()
    {
        if (_audioSource == null || _shootClip == null) return;

        _audioSource.pitch = _randomizePitch ? Random.Range(_pitchRange.x, _pitchRange.y) : 1f;

        _audioSource.PlayOneShot(_shootClip);
    }

}
