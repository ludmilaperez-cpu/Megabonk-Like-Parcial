using UnityEngine;
using UnityEngine.InputSystem;

#region Strategy
public interface IEnemyStrategy
{
    void Execute(Enemy enemy);
}

public class ChaseStrategy : IEnemyStrategy
{
    public void Execute(Enemy enemy)
    {
        enemy.Move();
    }
}

public class AttackStrategy : IEnemyStrategy
{
    public void Execute(Enemy enemy)
    {
        enemy.AttackBehaviour();
    }
}
#endregion

public class Enemy : MonoBehaviour
{
    [SerializeField] float _health;
    private float _currentHealth;

    public EnemyType enemyType;

    [Header("Flyweight - Shared Enemy Data")]
    [SerializeField] private EnemyData enemyData;
    [Header("Look Up Table")]
    [SerializeField] private int enemyLevel = 0;
    [Header("Experience")]
    [SerializeField] private GameObject experienceOrbPrefab;

    [SerializeField] private int experienceReward;
    [Header("Coins")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField]
    [Range(0f, 1f)]
    private float experienceDropChance = 0.6f;

    private int[] damageTable =
    {
        20,
        40,
        80,
        100,
        120
    };
    private int[] healthTable =
    {
        50,
        100,
        150,
        250,
        350
    };

    private Transform player;
    private PlayerController playerController;
    private float attackTimer;
    private int damage;

    private IEnemyStrategy currentStrategy;

    private ChaseStrategy chaseStrategy;
    private AttackStrategy attackStrategy;

    [Header("Gravedad")]
    [SerializeField] float _gravityMultiplier = 1f;
    [SerializeField] LayerMask _groundLayer;
    private float _gravity = -9.81f;
    private float _velocity;
    private Vector3 _direction;
    private bool _isGrounded;
    private float _feetOffset;
    private float _halfHeight;

    private bool IsBlocked()
    {
        bool adShowing = AdsRewarded.Instance != null && AdsRewarded.Instance.IsAdShowing;
        bool notPlaying = GameManager.instance != null &&
                          GameManager.instance.GetCurrentState() != GameManager.GameState.Playing;

        return player == null || playerController == null || playerController.IsDead || adShowing || notPlaying;
    }

    private void Awake()
    {
        experienceReward = RemoteConfigManager.Instance.experienceValue;

        if (_groundLayer.value == 0) _groundLayer = LayerMask.GetMask("Ground");

        Bounds bounds = ModelUtils.GetBounds(transform);
        _feetOffset = transform.position.y - bounds.min.y;
        _halfHeight = Mathf.Max(bounds.extents.y, 0.5f);
    }

    void StartSetup()
    {
        _currentHealth = _health;

        if (playerController == null) playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null) player = playerController.transform;

        chaseStrategy = new ChaseStrategy();
        attackStrategy = new AttackStrategy();

        damage = damageTable[Mathf.Clamp(enemyLevel, 0, damageTable.Length - 1)];

        currentStrategy = chaseStrategy;

        _velocity = 0f;
        _isGrounded = false;
    }

    private void OnEnable()
    {
        StartSetup();
    }

    void Update()
    {
        if (IsBlocked())
            return;

        _direction = Vector3.zero;
        UpdateStrategy();
        currentStrategy?.Execute(this);
        ApplyGravity();
        ApplyMovement();
    }

    void UpdateStrategy()
    {
        float distance = Vector3.Distance(
            transform.position, player.position);

        if (distance <= enemyData.attackRange) currentStrategy = attackStrategy;
        else currentStrategy = chaseStrategy;
    }

    public void Move()
    {
        Vector3 seekDirection = (player.position - transform.position).normalized;
        Vector3 separationDirection = GetSeparationForce();
        Vector3 finalDirection = (seekDirection + separationDirection).normalized;
        finalDirection.y = 0f;

        _direction = finalDirection;

        if (finalDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(finalDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, enemyData.rotationSpeed * Time.deltaTime);
        }
    }

    public void AttackBehaviour()
    {
        attackTimer += Time.deltaTime;

        if (attackTimer >= enemyData.attackCooldown)
        {
            attackTimer = 0f;

            if (playerController != null) playerController.TakeDamage(damage);
        }
    }

    Vector3 GetSeparationForce()
    {
        Collider[] nearbyEnemies = Physics.OverlapSphere(transform.position, enemyData.separationRadius);
        Vector3 separation = Vector3.zero;

        foreach (Collider col in nearbyEnemies)
        {
            if (col.gameObject == gameObject)
                continue;

            if (!col.CompareTag("Enemy"))
                continue;

            Vector3 diff = transform.position - col.transform.position;
            diff.y = 0f;
            float distance = diff.magnitude;

            if (distance <= 0.001f)
                continue;

            if (distance < enemyData.personalSpace)
            {
                separation += diff.normalized * (enemyData.personalSpace - distance);
            }
        }

        return separation * enemyData.separationStrength;
    }

    void OnDrawGizmosSelected()
    {
        if (enemyData == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, enemyData.separationRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, enemyData.personalSpace);
    }

    private void DisableSetup()
    {
        WaveSpawner waveSpawner = FindAnyObjectByType<WaveSpawner>();

        if (waveSpawner != null && waveSpawner.currentWaveIndex < waveSpawner.waves.Length)
        {
            waveSpawner.waves[waveSpawner.currentWaveIndex].enemiesLeft--;

            _currentHealth = 0;
            player = null;
            chaseStrategy = null;
            attackStrategy = null;
            damage = 0;
            currentStrategy = null;
        }
    }

    public void TakeDamage(float dmg)
    {
        _currentHealth -= dmg;

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    public void SetLevel(int level)
    {
        enemyLevel = Mathf.Clamp(level, 0, damageTable.Length - 1);
        damage = damageTable[enemyLevel];

        Debug.Log("Enemy Level: " + enemyLevel +
                 " Damage: " + damage);
    }

    public void Die()
    {
        DropExperience();
        DropCoin();
        ItemDropper.TryDrop(transform.position);
        DisableSetup();
        EnemyFactory.Instance.ReturnObject(this, enemyType);
    }

    private void DropExperience()
    {
        if (Random.value > experienceDropChance)
            return;

        if (experienceOrbPrefab == null)
            return;

        Object orb = ObjectFactory.Instance.GetObject(experienceOrbPrefab.GetComponent<Object>().objectType);
        orb.transform.SetPositionAndRotation(transform.position, Quaternion.identity);

        ExperienceOrb experienceOrb = orb.GetComponent<ExperienceOrb>();

        if (experienceOrb != null)
        {
            experienceOrb.SetExperience(experienceReward);
        }
    }
    private void ApplyGravity()
    {
        if (IsGrounded() && _velocity < 0f)
        {
            _velocity = -1f;
        }
        else
        {
            _velocity += _gravity * _gravityMultiplier * Time.deltaTime;
        }

        _direction.y = _velocity;
    }

    private void ApplyMovement()
    {
        Vector3 movement = _direction * enemyData.moveSpeed * Time.deltaTime;
        transform.position += new Vector3(movement.x, 0f, movement.z);

        float feet = transform.position.y - _feetOffset;
        Vector3 rayOrigin = new Vector3(transform.position.x, feet + _halfHeight, transform.position.z);

        if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, Mathf.Infinity, _groundLayer, QueryTriggerInteraction.Ignore))
        {
            _isGrounded = false;
            _velocity = 0f;
            return;
        }

        float newFeet = feet + movement.y;
        _isGrounded = newFeet <= hit.point.y;
        if (_isGrounded) newFeet = hit.point.y;

        transform.position += Vector3.up * (newFeet - feet);
    }

    private bool IsGrounded() => _isGrounded;

    private void DropCoin()
    {
        if (coinPrefab == null)
            return;

        Object coin = ObjectFactory.Instance.GetObject(coinPrefab.GetComponent<Object>().objectType);
        coin.transform.SetPositionAndRotation(transform.position, Quaternion.identity);

        Debug.Log("El enemigo solto una moneda");
    }
}