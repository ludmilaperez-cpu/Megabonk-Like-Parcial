using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float rotationSpeed = 5f;

    [Header("Ataque")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Patrones de Ataque")]
    [SerializeField] private BossAttack[] attacks;
    [Header("Vida")]
    [SerializeField] private float maxHealth = 1000f;

    [Header("Gravedad")]
    [SerializeField] private float _gravityMultiplier = 1f;
    [SerializeField] private LayerMask _groundLayer;
    private float _gravity = -9.81f;
    private float _velocity;
    private Vector3 _direction;
    private bool _isGrounded;
    private float _feetOffset;
    private float _halfHeight;

    private float currentHealth;
    private Transform player;
    private float attackTimer;

    public Transform Player => player;

    private bool IsBlocked()
    {
        bool adShowing = AdsRewarded.Instance != null && AdsRewarded.Instance.IsAdShowing;
        bool notPlaying = GameManager.instance != null &&
                          GameManager.instance.GetCurrentState() != GameManager.GameState.Playing;

        return player == null || adShowing || notPlaying;
    }

    private void Start()
    {
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;

        if (_groundLayer.value == 0) _groundLayer = LayerMask.GetMask("Ground");

        Bounds bounds = ModelUtils.GetBounds(transform);
        _feetOffset = transform.position.y - bounds.min.y;
        _halfHeight = Mathf.Max(bounds.extents.y, 0.5f);
    }

    private void Update()
    {
        if (IsBlocked())
            return;

        MoveToPlayer();
        ApplyGravity();
        ApplyMovement();

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown)
        {
            attackTimer = 0f;
            ExecuteRandomAttack();
        }
    }

    private void MoveToPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;

        _direction = direction;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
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
        Vector3 movement = _direction * moveSpeed * Time.deltaTime;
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

    private void ExecuteRandomAttack()
    {
        if (attacks == null || attacks.Length == 0)
        {
            Debug.LogWarning("Boss sin ataques asignados.");
            return;
        }

        int randomAttack = Random.Range(0, attacks.Length);

        if (attacks[randomAttack] == null)
        {
            Debug.LogError("Ataque " + randomAttack + " no asignado en el Inspector.");
            return;
        }

        attacks[randomAttack].Execute(this);
    }

    public void SpawnProjectile(Vector3 targetPosition)
    {
        GameObject projectile = Instantiate(projectilePrefab, Vector3.zero, Quaternion.identity);

        BossProjectile proj = projectile.GetComponent<BossProjectile>();

        if (proj != null)
        {
            proj.SetTarget(targetPosition);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        Debug.Log("Boss HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Boss derrotado");
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        BossSpawner spawner = FindAnyObjectByType<BossSpawner>();

        if (spawner != null)
        {
            spawner.BossDied();
        }
    }
}