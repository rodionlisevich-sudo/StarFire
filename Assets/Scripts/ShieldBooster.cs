using UnityEngine;

public class ShieldBooster : MonoBehaviour
{
    public float speed = 1f;

    private void FixedUpdate()
    {
        //–ух вниз
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y < -10f) { gameObject.SetActive(false); }// якщо бустер вилет≥в далеко за нижню межу Ч видал€Їмо его

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
            if (collision.CompareTag("Player"))
            {
                gameObject.SetActive(false); // Ѕустер зникаЇ при з≥ткненн≥ з гравцем
                MagneticShieldEffect magneticShieldEffect = collision.GetComponent<MagneticShieldEffect>();
                if (magneticShieldEffect != null)
                {
                    magneticShieldEffect.ActivateShield(false);
                    Debug.LogWarning("Magnetic Shield Booster effect applied to the player.");
                }
                else
                {
                    Debug.LogWarning("MagneticShieldEffect component not found on the player.");
                }
            }
    }
}

