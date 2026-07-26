using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    public float delay = 1f; // Час тривання анімації
    void FixedUpdate() 
    {
        delay -= Time.fixedDeltaTime; // Зменшуємо час затримки
        if (delay <= 0f)
        {
            //Destroy(gameObject, delay); 
            gameObject.SetActive(false); // Активуємо об'єкт, щоб анімація почалася відразу
            delay = 0.2f; // Скидаємо таймер для наступного використання
        }
    }
}