using UnityEngine;
using TMPro;

public class AutoShooting : MonoBehaviour
{
    [Header("Налаштування зброї")]
    public GameObject bulletPrefab;
    public Transform firePoint;     // Точка, звідки вилітають кулі
    public float fireRate = 0.5f;   // Швидкість стрільби
    public float detectionRange = 8f; // Дистанція виявлення ворога
    public LayerMask enemyLayer;    // Шар, на якому знаходяться вороги
    public float rayWidth = 1.0f;      // Ширина променя
    public float leftOffset = 0.2f;    // Зміщення вліво

    public int WeaponDamage = 25; // Базова шкода зброї
    

    private float nextFireTime;

    public string weaponID; // Ідентифікатор зброї для отримання рівня покращки   

    public int damagePerLevel = 5; // Додаткова шкода за кожен рівень покращки

    UpgradeSlot upgradeslot;    

   


    void FixedUpdate()
    {
     
            // Перевіряємо, чи є ворог попереду корабля
            if (IsEnemyInSight() && Time.timeSinceLevelLoad >= nextFireTime)
            {
                Debug.Log("Ворог виявлено! Вогонь!");
                Shoot();
                nextFireTime = Time.timeSinceLevelLoad + fireRate;
            }
    }

   public void FireBoosterEfect() 
    {
        gameObject.SetActive(true); // Активуємо ефект на гравці
    }

    bool IsEnemyInSight()
    {
        // Розраховуємо початкову точку зі зміщенням вліво (Vector2.left * leftOffset)
        Vector2 origin = (Vector2)transform.position + (Vector2.left * leftOffset);

        // BoxCast: позиція, розмір (ширина, висота), кут, напрямок, дистанція, шар
        RaycastHit2D hit = Physics2D.BoxCast(origin, new Vector2(rayWidth, 0.1f), 0, Vector2.up, detectionRange, enemyLayer);

        return hit.collider != null;
    }

    void Shoot()
    {
        // 1. Замість Instantiate беремо об'єкт із пулу
        GameObject newBullet = ObjectPooler.Instance.SpawnFromPool("Bullet", firePoint.position, transform.rotation);
        ObjectPooler.Instance.SpawnFromPool("ShootFire", new Vector2(firePoint.position.x, firePoint.position.y + 0.2f), transform.rotation);
        if (newBullet != null)
        {
            // 2. Отримуємо скрипт Bullet
            Bullet bulletScript = newBullet.GetComponent<Bullet>();

            if (bulletScript != null)
            {
                // 3. Зчитуємо рівень прокачки саме для цієї гармати
                int currentlvl = PlayerPrefs.GetInt(weaponID + "_Level", 0);
                Debug.Log(weaponID + " поточний рівень: " + currentlvl);

                // 4. Розраховуємо та ПЕРЕЗАПИСУЄМО шкоду (важливо, бо в пулі могла лишитися стара шкода)
                int finalDamage = WeaponDamage + (currentlvl * damagePerLevel);
                bulletScript.damage = finalDamage;

                Debug.Log(weaponID + " вистрілив із пулу! Шкода: " + bulletScript.damage);
            }
        }
    }

    // Візуалізація променя в редакторі (для зручності налаштування)
    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Vector3 origin = transform.position + (Vector3.left * leftOffset);
        // Малюємо куб, який показує зону виявлення
        Gizmos.DrawWireCube(origin + Vector3.up * (detectionRange / 2), new Vector3(rayWidth, detectionRange, 0));
    }

    
}
