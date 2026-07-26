using UnityEngine;

public class ShootingEnemy : MonoBehaviour
{
   // public GameObject bulletPrefab; // Префаб ворожої кулі
    public Transform firePoint;     // Точка вильоту (можна створити пустий об'єкт знизу ворога)
    public float fireRate = 2f;     // Раз на скільки секунд стріляти
    private float nextFireTime;
    public bool smartEnemy = true; // Чи є цей ворог "розумним" (Розумні у SampleScene ,тупі в Score)
    public bool isInFormation = true; // Чи знаходиться ворог у формації
    public string BulletType = "EnemyBullet"; // Тип кулі для пулу


    void Update()
    {
        if (smartEnemy == false)
        {  
           isInFormation = true; // Вимикаємо перевірку для тупих ворогів щоб вони стріляли завжди
        }
        else 
        {
            SmartEnemy smartEnemy = GetComponent<SmartEnemy>();
            isInFormation = smartEnemy.isInFormation;
        }
        // Проста логіка стрільби за таймером
        if (Time.time >= nextFireTime)
        {
            if (isInFormation)
            {
                Shoot();
            }
            // Додаємо трохи рандому, щоб вороги не стріляли одночасно
            nextFireTime = Time.time + fireRate + Random.Range(-0.5f, 0.5f);

        }
    }

    void Shoot()
    {
        if (firePoint != null)
        {
            //Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            ObjectPooler.Instance.SpawnFromPool(BulletType, firePoint.position, transform.rotation);
        }
    }
}