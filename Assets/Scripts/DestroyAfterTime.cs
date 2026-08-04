using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    public float delay = 1f; // Час тривання анімації

    private float currentDelay; // Поточний час затримки
    void Start()
    {
      currentDelay = delay; // Зберігаємо поточний час затримки для використання в Destroy
    }
    void FixedUpdate() 
    {
        currentDelay -= Time.fixedDeltaTime; // Зменшуємо час затримки
        if (currentDelay <= 0f)
        {
            //Destroy(gameObject, delay); 
            gameObject.SetActive(false); // Активуємо об'єкт, щоб анімація почалася відразу
            currentDelay = delay; // Скидаємо таймер для наступного використання
        }
    }
}