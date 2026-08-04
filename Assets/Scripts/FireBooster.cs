using UnityEngine;

public class FireBooster : MonoBehaviour
{
    public float speed = 1f;
    public float EffectTime = 5f; // “ривал≥сть ефекту в секундах
    private bool isPlayerCollided = false; // „и з≥ткнувс€ з гравцем
    

    void Update()
    {
        // –ух вниз
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // якщо бустер вилет≥в далеко за нижню межу Ч видал€Їмо його
        if (transform.position.y < -10f)
        {
            gameObject.SetActive(false); // Ѕустер зникаЇ
        }
        if (isPlayerCollided)
        {

            if (gameObject.activeSelf)
            {
                EffectTime -= Time.deltaTime; // «меншуЇмо час ефекту
                if (EffectTime <= 0f)
                {
                   
                    isPlayerCollided = false; // —кидаЇмо стан з≥ткненн€
                }
            }
        }
    }

    /*public void ActivateBooster()
    {
       // boosterEffect.SetActive(true); // јктивуЇмо бустер
    }*/

    // ћетод дл€ обробки з≥ткненн€ з гравцем
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameObject.SetActive(false);
            isPlayerCollided = true;
            
            FireEffect fireeffect = collision.GetComponent<FireEffect>();
            if (fireeffect != null)
            {
                fireeffect.ActivateBooster(false);
                Debug.LogWarning("Fire Booster effect applied to the player.");
            }
            else
            {
                Debug.LogWarning("FireEffect component not found on the player.");

            }
        }
   }   
}
