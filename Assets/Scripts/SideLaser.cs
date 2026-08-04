using UnityEngine;
using System.Collections;

public class SideLaser : MonoBehaviour
{
    private LineRenderer lineRenderer;
    public float warningDuration = 1.5f; // Час прицілювання
    public float laserDuration = 0.5f;  // Час самого пострілу
    public int damage = 20;

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
    }

    public void FireLaser(Vector3 startPos, Vector3 endPos)
    {
        StartCoroutine(LaserRoutine(startPos, endPos));
    }

    IEnumerator LaserRoutine(Vector3 start, Vector3 end)
    {
        lineRenderer.enabled = true;

        // --- ФАЗА 1: Прицілювання (Тонка лінія) ---
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);

        yield return new WaitForSeconds(warningDuration);

        // --- ФАЗА 2: Постріл (Товста лінія) ---
        lineRenderer.startWidth = 0.3f;
        lineRenderer.endWidth = 0.3f;

        // Перевірка зіткнення променем (Raycast)
        RaycastHit2D hit = Physics2D.Raycast(start, end - start, Vector3.Distance(start, end));
        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            hit.collider.GetComponent<Health>()?.TakeDamage(damage);
        }

        yield return new WaitForSeconds(laserDuration);

        lineRenderer.enabled = false;
        gameObject.SetActive(false); // Повертаємо в пул
    }
}

