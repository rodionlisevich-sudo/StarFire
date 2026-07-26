using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 7f;
    public int damage = 10;

    void Update()
    {
        // Летить вниз
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        // Видаляємо, якщо вилетіла за екран
        if (transform.position.y < -10f)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Health playerHealth = collision.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage); // Ворог знімає 10 HP
            }
            gameObject.SetActive(false);
        }
        else if (collision.CompareTag("Shield"))
        {
            ShieldHealth shieldHealth = collision.GetComponent<ShieldHealth>();
            if (shieldHealth != null)
            {
                shieldHealth.TakeDamage(damage); // Ворог знімає 10 HP
            }
            gameObject.SetActive(false);
        }
    }
}
