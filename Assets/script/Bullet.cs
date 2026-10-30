using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Настройки пули")]
    public float speed = 50f;
    public float damage = 25f;
    public float lifeTime = 3f;
    public LayerMask hitMask;

    [Header("Звук попадания")]
    public AudioClip hitSound; // Сюда перетащим звук удара

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        float moveDistance = speed * Time.deltaTime;
        RaycastHit hit;

        // Пускаем луч из пули вперед
        if (Physics.Raycast(transform.position, transform.forward, out hit, moveDistance, hitMask))
        {
            // Если попали в игрока — игнорируем его
            if (hit.collider.CompareTag("Player") || hit.collider.GetComponent<CharacterController>() != null)
            {
                transform.Translate(Vector3.forward * moveDistance);
                return;
            }

            // Наносим урон врагу
            Enemy enemy = hit.collider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            // === ПРОИГРЫВАЕМ ЗВУК УДАРА ===
            if (hitSound != null)
            {
                // Создаем пустой объект для звука прямо в точке попадания
                GameObject audioObj = new GameObject("HitSound");
                audioObj.transform.position = hit.point;
                
                AudioSource aSource = audioObj.AddComponent<AudioSource>();
                aSource.clip = hitSound;
                
                // Настраиваем 3D звук (слышно от места удара)
                aSource.spatialBlend = 1f; 
                aSource.minDistance = 2f;  
                aSource.maxDistance = 25f; 
                
                aSource.Play();
                Destroy(audioObj, hitSound.length); // Удаляем звук, когда он доиграет
            }

            Destroy(gameObject); // Уничтожаем пулю
            return;
        }

        // Если ни во что не попали, двигаем пулю дальше
        transform.Translate(Vector3.forward * moveDistance);
    }
}