using UnityEngine;
using System.Collections.Generic;

public class FormationManager : MonoBehaviour
{
    [Header("Налаштування сітки")]
    public int rows = 3;            // Скільки рядів
    public int columns = 6;         // Скільки ворогів у ряду
    public float spacingX = 1.5f;   // Відстань по горизонталі
    public float spacingY = 1.2f;   // Відстань по вертикалі

    [Header("Рух всієї групи")]
    public float amplitude = 2f;    // На скільки метрів відлітає вбік
    public float speed = 1.5f;      // Швидкість гойдання

    private Vector3 startPosition;
    private List<Vector3> gridPositions = new List<Vector3>();

    void Awake()
    {
        startPosition = transform.position;
        CalculateGrid();
    }

    void Update()
    {
        // Плавно гойдаємо весь об'єкт Formation вліво-вправо
        float xOffset = Mathf.Sin(Time.time * speed) * amplitude;
        transform.position = startPosition + new Vector3(xOffset, 0, 0);

        float yOffset = Mathf.Cos(Time.time * speed * 0.5f) * (amplitude / 2f); // повільніше гойдаємо вгору-вниз
        transform.position += new Vector3(0, yOffset, 0);
    }

    // Розраховує локальні координати для кожної "комірки" сітки
    void CalculateGrid()
    {
        gridPositions.Clear();
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                // Розрахунок так, щоб центр сітки збігався з позицією об'єкта
                float x = (col - (columns - 1) / 2f) * spacingX;
                float y = -row * spacingY;
                gridPositions.Add(new Vector3(x, y, 0));
            }
        }
    }

    // Цю функцію викликатиме ворог, щоб дізнатися свою точку
    public Vector3 GetTargetLocalPosition(int index)
    {
        if (index < 0 || index >= gridPositions.Count) return Vector3.zero;
        return gridPositions[index];
    }

    // Візуалізація сітки в Unity Editor (жовті квадратики)
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        float xStart = -(columns - 1) / 2f * spacingX;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector3 pos = transform.position + new Vector3(xStart + c * spacingX, -r * spacingY, 0);
                Gizmos.DrawWireCube(pos, new Vector3(0.5f, 0.5f, 0.1f));
            }
        }
    }
}
