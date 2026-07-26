using UnityEngine;

public class ObjectMove : MonoBehaviour
{
    [Header("Налаштування руху")]
    [Tooltip("Швидкість руху")]
    public float speed = 2f;
    [Tooltip("Амплітуда (висота підйому вгору/вниз)")]
    public float amplitude = 1f;

    private Vector3 startPos;

    void Start()
    {
        // Зберігаємо початкову позицію об'єкта
        startPos = transform.position;
    }

    void Update()
    {
        // Вираховуємо нову Y-координату за допомогою синуса
        float newY = startPos.y + Mathf.Sin(Time.time * speed) * amplitude;

        // Оновлюємо позицію об'єкта
        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }
}
