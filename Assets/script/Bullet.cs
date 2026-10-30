using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 50f;
    public float damage = 25f;
    public float lifeTime = 3f;
    public LayerMask hitMask;

    [Header("Звук попадания")]
    public AudioClip hitSound;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        float moveDistance = speed * Time.deltaTime;
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, moveDistance, hitMask))
        {
            // Игнорируем игрока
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

            // Звук попадания
            if (hitSound != null)
            {
                GameObject audioObj = new GameObject("HitSound");
                audioObj.transform.position = transform.position;
                
                AudioSource aSource = audioObj.AddComponent<AudioSource>();
                aSource.clip = hitSound;
                
                // 3D звук
                aSource.spatialBlend = 1f;
                aSource.minDistance = 2f;
                aSource.maxDistance = 15f;
                
                aSource.Play();
                Destroy(audioObj, hitSound.length);
            }

            Destroy(gameObject);
            return;
        }

        transform.Translate(Vector3.forward * moveDistance);
    }
}