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
    [SerializeField] private float maxHealth = 1000f; //a

    private float currentHealth;
    private Transform player;
    private float attackTimer;

    public Transform Player => player;

    private void Start()
    {
        currentHealth = maxHealth;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;
    }

    private void Update() //persigue al player
    {
        if (player == null)
            return;

        MoveToPlayer();

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown) //atq luego de cd
        {
            attackTimer = 0f;

            ExecuteRandomAttack();
        }
    }

    private void MoveToPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;

        direction.y = 0f;

        transform.position += direction * moveSpeed * Time.deltaTime;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation,rotationSpeed * Time.deltaTime);
        }
    }

    private void ExecuteRandomAttack() //comprueba si hay atqs y elige uno aleatorio del array
    {
        if (attacks == null || attacks.Length == 0)
        {
            Debug.LogWarning("Boss sin ataques asignados.");
            return;
        }

        int randomAttack =Random.Range(0, attacks.Length);

        if (attacks[randomAttack] == null)
        {
            Debug.LogError("Ataque " + randomAttack + " no asignado en el Inspector.");
            return;
        }

        attacks[randomAttack].Execute(this);
    }

    public void SpawnProjectile(Vector3 targetPosition) //nuevo proyectil y le dice su destino
    {
        GameObject projectile =Instantiate(projectilePrefab,Vector3.zero,Quaternion.identity);

        BossProjectile proj =projectile.GetComponent<BossProjectile>();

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

    private void OnDestroy() //avisa al spawner que el boss murio
    {
        BossSpawner spawner =
            FindAnyObjectByType<BossSpawner>();

        if (spawner != null)
        {
            spawner.BossDied();
        }
    }
}
