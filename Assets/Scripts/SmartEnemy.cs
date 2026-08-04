using UnityEngine;

public class SmartEnemy : MonoBehaviour
{
    [Header("Налаштування руху")]
    public float speed = 5f;
    public float arrivalDistance = 0.1f;

    [HideInInspector] public FormationManager formation;
    [HideInInspector] public EnemyPath pathScript;
    [HideInInspector] public int myIndexInFormation;

    private int currentWaypointIndex = 0;
    private bool followingPath = true;
    public bool isInFormation = false;
    public bool isBoss = false;

    void Update()
    {
        if (isInFormation) return; // Якщо вже в сітці, нічого не робимо (батьківський об'єкт рухає нас)

        if (followingPath)
        {
            FollowPath();
        }
        else
        {
            FlyToFormationSlot();
        }
    }

    void FollowPath()
    {
        if (pathScript == null || pathScript.waypoints.Count == 0) return;

        Transform targetWaypoint = pathScript.waypoints[currentWaypointIndex];

        // 1. ПЛАВНИЙ ПОВОРОТ (це створює дугу)
        Vector3 direction = targetWaypoint.position - transform.position;
        if (direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;
            Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);

            // Чим менше число 5f, тим ширшою і плавнішою буде дуга повороту
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 4f * Time.deltaTime);
        }
        else
        {
            // Якщо напрямок нульовий (наприклад, ми вже на цілі), можна просто встановити точний поворот
           // transform.rotation = Quaternion.Euler(0, 0, 0);
           Debug.LogWarning($"SmartEnemy '{gameObject.name}' is exactly at the waypoint position. Skipping rotation.");
        }

        // 2. РУХ ВПЕРЕД (ворог летить туди, куди дивиться ніс)
        transform.Translate(Vector2.down * speed * Time.deltaTime);


        // 3. ПЕРЕВІРКА ДИСТАНЦІЇ
        if (Vector3.Distance(transform.position, targetWaypoint.position) < 2f)//було 1 стало 2 тому що так вороги ніби не кружляють
        {
            currentWaypointIndex++;
            if (currentWaypointIndex >= pathScript.waypoints.Count)
            {
                followingPath = false;
            }
        }
       
    }


    void FlyToFormationSlot()
    {
        if (formation == null) return;

        // Отримуємо світову позицію нашої "комірки" в сітці
        Vector3 targetLocalPos = formation.GetTargetLocalPosition(myIndexInFormation);
        Vector3 targetWorldPos = formation.transform.TransformPoint(targetLocalPos);

        RotateTowardsMovement(targetWorldPos);

        // Летимо до своєї комірки
        transform.position = Vector3.MoveTowards(transform.position, targetWorldPos, speed * Time.deltaTime);

        // Якщо прилетіли в сітку
        if (Vector3.Distance(transform.position, targetWorldPos) < arrivalDistance)
        {
            transform.SetParent(formation.transform);
            transform.localPosition = targetLocalPos;

            // ПРИМУСОВО ВИРІВНЮЄМО ВОРОГА (дивиться вниз)
            transform.localRotation = Quaternion.Euler(0, 0, 0);

            isInFormation = true;
        }
    }
    void RotateTowardsMovement(Vector3 targetPosition)
    {
        // Отримуємо напрямок до цілі
        Vector3 direction = targetPosition - transform.position;

        if (direction != Vector3.zero)
        {
            // Розраховуємо кут (для 2D це зазвичай вісь Z)
            // Додаємо -90 або 90 залежно від того, як намальований ваш спрайт (носом вгору чи вбік)
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;

            // Створюємо цільовий поворот
            Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);

            // Плавно повертаємо ворога (чим більше число 10, тим швидше поворот)
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }
    }


    // Метод для обробки зіткнення з гравцем
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!isBoss)    
                gameObject.SetActive(false); // Ворог зникає при зіткненні
            ObjectPooler.Instance.SpawnFromPool("explosionPrefab", transform.position, Quaternion.identity);
            //  логіка віднімання життя
            Health playerHealth = collision.GetComponent<Health>();
            int objectHealth = GetObjectHealth();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(objectHealth);
            }
        }
        else if (collision.CompareTag("Shield"))
        {
            
            //  логіка віднімання життя
            ShieldHealth shieldHealth = collision.GetComponent<ShieldHealth>();
            
            int shieldMaxHealth = shieldHealth != null ? shieldHealth.maxShieldHealth : 0;
            int objectHealth = GetObjectHealth();
            if (shieldHealth != null)
            {
                shieldHealth.TakeDamage(objectHealth);
            }

            if (shieldMaxHealth >=  objectHealth) 
            {
                gameObject.SetActive(false); // Ворог зникає при зіткненні
                ObjectPooler.Instance.SpawnFromPool("explosionPrefab", transform.position, Quaternion.identity);
            }
        }

        int GetObjectHealth()
        {
            return gameObject.GetComponent<Health>().maxHealth;
        }
    }
}

