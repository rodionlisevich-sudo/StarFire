using UnityEngine;


public class Enemy : MonoBehaviour
{
    public float speed = 5f;
    public bool isBoss = false; // Чи є цей ворог боссом
    public bool isSpinning = false; // Чи обертається цей ворог

    private float spinSpeed = 0f; // Швидкість обертання (0 - без обертання)

    // Призначте тут Transform візуальної частини (спрайт) ворога — дочірній об'єкт, який буде крутитись.
    // Якщо залишити порожнім, обертання застосовується до самого трансформу (але рух тепер в World space).
    public Transform visual;

    void Start()
        {
        // Встановлюємо швидкість обертання якщо ворог крутиться 
        if (isSpinning)
        {
           spinSpeed = Random.Range(-30f, 30f); // Наприклад, -30-30 градусів в секунду
        }
    }
    void Update()
    {
        // Рух вниз у світових координатах — завдяки цьому обертання візуалу не змінить напрям руху
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);

        // Обертання тільки візуального дочірнього об'єкта (щоб не міняти "фейсінг" об'єкта)
        if (spinSpeed != 0f)
        {
            if (visual != null)
            {
                visual.Rotate(Vector3.forward, spinSpeed * Time.deltaTime);
            }
            else
            {
                // Підтримка запасного варіанту: якщо не задано visual, обертаємо сам трансформ.
                // Оскільки рух виконується в Space.World, це не змінить напрямок руху.
                transform.Rotate(Vector3.forward, spinSpeed * Time.deltaTime);
            }
        }

        // Якщо ворог вилетів далеко за нижню межу — видаляємо його
        if (transform.position.y < -10f)
        {
            gameObject.SetActive(false);
        }
    }


    // Метод для обробки зіткнення з гравцем
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameObject.SetActive(false); // Ворог зникає при зіткненні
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
            gameObject.SetActive(false); // Ворог зникає при зіткненні
            //  логіка віднімання життя
            ShieldHealth shieldHealth = collision.GetComponent<ShieldHealth>();
            int objectHealth = GetObjectHealth();
            if (shieldHealth != null)
            {
                shieldHealth.TakeDamage(objectHealth);
            }
        }

        int GetObjectHealth()
        {
            return gameObject.GetComponent<Health>().maxHealth;
        }
    }

}