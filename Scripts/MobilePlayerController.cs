using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class SpaceShipController : MonoBehaviour
{
    [Header("Налаштування руху")]
    public float smoothTime = 0.1f;

    private Camera mainCamera;
    private Vector3 targetPosition;
    private Vector3 currentVelocity = Vector3.zero;
    private bool isDragging = false;

    // Межі екрана у світових координатах
    private Vector2 minBounds;
    private Vector2 maxBounds;

    void Awake()
    {
        mainCamera = Camera.main;
        targetPosition = transform.position;
        CalculateBounds();
    }

    // Оновлюємо межі кожного разу (корисно, якщо екран повертається)
    void CalculateBounds()
    {
        float distance = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        // Отримуємо кути екрана в координатах світу
        minBounds = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, distance));
        maxBounds = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, distance));

        // Враховуємо розмір спрайта, щоб він не вилізав на половину за край
        var spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            float halfWidth = spriteRenderer.bounds.extents.x;
            float halfHeight = spriteRenderer.bounds.extents.y;

            minBounds.x += halfWidth;
            maxBounds.x -= halfWidth;
            minBounds.y += halfHeight;
            maxBounds.y -= halfHeight;
        }
    }

    void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null) return;

        if (pointer.press.wasPressedThisFrame)
        {
            Vector2 screenPosition = pointer.position.ReadValue();

            // Якщо натиск по UI — ігноруємо початок перетягування
            if (!IsPointerOverUI(screenPosition))
            {
                isDragging = true;
                targetPosition = ScreenToWorld(screenPosition);

                // Застосовуємо обмеження (Clamp) одразу, щоб уникнути стрибка
                targetPosition.x = Mathf.Clamp(targetPosition.x, minBounds.x, maxBounds.x);
                targetPosition.y = Mathf.Clamp(targetPosition.y, minBounds.y, maxBounds.y);
            }
            else
            {
                isDragging = false;
            }
        }

        if (pointer.press.wasReleasedThisFrame) isDragging = false;

        if (isDragging)
        {
            Vector2 screenPosition = pointer.position.ReadValue();
            targetPosition = ScreenToWorld(screenPosition);

            // Застосовуємо обмеження (Clamp)
            targetPosition.x = Mathf.Clamp(targetPosition.x, minBounds.x, maxBounds.x);
            targetPosition.y = Mathf.Clamp(targetPosition.y, minBounds.y, maxBounds.y);
        }

        // Рух з плавністю
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref currentVelocity,
            smoothTime
        );
    }

    Vector3 ScreenToWorld(Vector2 screenPosition)
    {
        float distanceToCamera = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);
        Vector3 point = new Vector3(screenPosition.x, screenPosition.y, distanceToCamera);
        Vector3 worldPoint = mainCamera.ScreenToWorldPoint(point);
        worldPoint.z = transform.position.z;
        return worldPoint;
    }

    // Перевіряємо, чи знаходиться позиція в UI елементі (робить raycast через EventSystem)
    bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;
        var eventData = new PointerEventData(EventSystem.current) { position = screenPosition };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results.Count > 0;
    }
}