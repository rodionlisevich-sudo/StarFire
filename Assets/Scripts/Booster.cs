using UnityEngine;

public class Booster : MonoBehaviour
{
    public float speed = 1f;

    void Update()
    {
        // –ух вниз
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // якщо бустер вилет≥в далеко за нижню межу Ч видал€Їмо його
        if (transform.position.y < -10f)
        {
            gameObject.SetActive(false); // Ѕустер зникаЇ
        }
    }

    // ћетод дл€ обробки з≥ткненн€ з гравцем
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameObject.SetActive(false); // Ѕустер зникаЇ при з≥ткненн≥
            //  лог≥ка додаванн€ житт€
            Health playerHealth = collision.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.AddHealth(25); // при з≥ткненн≥ додаЇ 25 HP
            }
        }
    }
}
