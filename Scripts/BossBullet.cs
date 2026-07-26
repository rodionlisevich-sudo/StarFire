using UnityEngine;

public class BossBullet : MonoBehaviour
{
    public float speed = 7f;

    void Update()
    {
        // Куля летить "вперед" відносно свого повороту
        transform.Translate(Vector2.up * speed * Time.deltaTime);

        if (transform.position.y < -10f || transform.position.y > 10f || transform.position.x < -10 || transform.position.x > 10) gameObject.SetActive(false); // Деактивуємо кулю, якщо вона виходить за межі екрану
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(50); // Босс знімає 50 HP
            }
            gameObject.SetActive(false); // Деактивуємо кулю замість знищення
        }
    }
}
