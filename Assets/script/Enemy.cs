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
    public float chaseRange = 15f; // Дистанция, на которой враг замечает игрока и бежит к нему
    public float patrolRadius = 10f; // Радиус, в котором враг будет гулять, если игрок далеко
    public float patrolWaitTime = 2f; // Сколько секунд стоит на месте, прежде чем пойти в новую точку

    [Header("Ссылки")]
    public Transform player;
    
    [Header("Звук смерти")]
    public AudioClip deathSound;

    private NavMeshAgent agent;
    private float nextAttackTime;
    
    // Переменные для патрулирования
    private bool isPatrolling = false;
    private float patrolTimer = 0f;
    private Vector3 startPosition; // Где изначально появился враг

    void Start()
    {
        currentHealth = maxHealth;
        agent = GetComponent<NavMeshAgent>();
        startPosition = transform.position; // Запоминаем точку спавна
        
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // Считаем дистанцию до игрока
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // === ЛОГИКА ПОВЕДЕНИЯ ===
        if (distanceToPlayer <= chaseRange)
        {
            // ИГРОК РЯДОМ — Атакуем или преследуем
            isPatrolling = false; // Выключаем патрулирование
            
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
            // ИГРОК ДАЛЕКО — Патрулируем
            if (!isPatrolling)
            {
                isPatrolling = true;
                agent.isStopped = false;
                patrolTimer = 0f; // Сбрасываем таймер ожидания
            }

            Patrol();
        }
    }

    // === МЕТОД ПАТРУЛИРОВАНИЯ ===
    void Patrol()
    {
        // Если враг дошел до точки или стоит на месте
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            patrolTimer -= Time.deltaTime;
            
            // Если постоял достаточно — ищем новую точку
            if (patrolTimer <= 0f)
            {
                Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
                randomDirection += startPosition; // Ищем точку вокруг места спавна
                
                NavMeshHit hit;
                // Проверяем, что точка находится на NavMesh (на полу)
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

        Destroy(gameObject);
    }
}