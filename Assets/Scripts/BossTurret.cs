using UnityEngine;

public class BossTurret : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 1.5f;
    public float rotationSpeed = 5f; // Швидкість повороту турелі

    private float nextFireTime;
    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null) return;

        // 1. Поворот турелі в бік гравця
        Vector2 direction = (Vector2)player.position - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Плавно повертаємо турель (опціонально, для краси)
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle - 90f);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        // 2. Стрільба за таймером
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate + Random.Range(-0.2f, 0.2f);
        }
    }

    void Shoot()
    {
       // Instantiate(bulletPrefab, firePoint.position, transform.rotation);
        GameObject bullet = ObjectPooler.Instance.SpawnFromPool("BossBullet", firePoint.position, transform.rotation);

    }
}
