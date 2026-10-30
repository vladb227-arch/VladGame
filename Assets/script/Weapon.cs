using UnityEngine;

public class Weapon : MonoBehaviour
{
    public float fireRate = 0.2f;
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;
    
    public AudioClip shootSound;
    private AudioSource audioSource;

    private float nextTimeToFire = 0f;
    private bool isShooting = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isShooting && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab != null && bulletSpawnPoint != null)
        {
            Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
            if (audioSource != null && shootSound != null)
                audioSource.PlayOneShot(shootSound);
        }
    }

    public void SetShooting(bool isPressed)
    {
        isShooting = isPressed;
    }
}