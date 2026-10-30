using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [Header("Характеристики")]
    public float maxHealth = 100f;
    private float currentHealth;
    public float damageToPlayer = 10f;
    public float attackRange = 2f;
    public float attackCooldown = 1f;
    
    [Header("Настройки поведения")]
    public float chaseRange = 15f; 
    public float patrolRadius = 10f; 
    public float patrolWaitTime = 2f; 

    [Header("Ссылки")]
    public Transform player;
    
    [Header("Звук смерти")]
    public AudioClip deathSound;

    private NavMeshAgent agent;
    private float nextAttackTime;
    
    private bool isPatrolling = false;
    private float patrolTimer = 0f;
    private Vector3 startPosition;

    void Start()
    {
        currentHealth = maxHealth;
        agent = GetComponent<NavMeshAgent>();
        startPosition = transform.position;
        
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= chaseRange)
        {
            isPatrolling = false;
            
            if (distanceToPlayer <= attackRange)
            {
                agent.isStopped = true;
                if (Time.time >= nextAttackTime)
                {
                    Attack();
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
            else
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
        }
        else
        {
            if (!isPatrolling)
            {
                isPatrolling = true;
                agent.isStopped = false;
                patrolTimer = 0f;
            }
            Patrol();
        }
    }

    void Patrol()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            patrolTimer -= Time.deltaTime;
            
            if (patrolTimer <= 0f)
            {
                Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
                randomDirection += startPosition; 
                
                NavMeshHit hit;
                if (NavMesh.SamplePosition(randomDirection, out hit, patrolRadius, 1))
                {
                    agent.SetDestination(hit.position);
                }
                patrolTimer = patrolWaitTime;
            }
        }
    }

    void Attack()
    {
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats != null)
        {
            stats.TakeDamage(damageToPlayer);
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        // 1. Звук смерти
        if (deathSound != null)
        {
            GameObject audioObj = new GameObject("DeathSound");
            audioObj.transform.position = transform.position;
            
            AudioSource aSource = audioObj.AddComponent<AudioSource>();
            aSource.clip = deathSound;
            
            aSource.spatialBlend = 1f; 
            aSource.rolloffMode = AudioRolloffMode.Linear; 
            aSource.minDistance = 2f;  
            aSource.maxDistance = 20f; 
            
            aSource.Play();
            Destroy(audioObj, deathSound.length); 
        }

        // 2. Сообщаем GameManager, что враг убит
        if (GameManager.instance != null)
        {
            GameManager.instance.EnemyKilled();
        }

        // 3. Уничтожаем врага
        Destroy(gameObject);
    }
}