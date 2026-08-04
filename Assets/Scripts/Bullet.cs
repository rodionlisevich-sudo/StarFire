using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 0;

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);

        // Видаляємо кулю, якщо вона вилетіла за екран
        if (transform.position.y > 10f) //Destroy(gameObject);
            {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Health enemyHealth = collision.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage); //куля знімає  HP
            }
            //Destroy(gameObject);
            gameObject.SetActive(false);
        }
    }
}
