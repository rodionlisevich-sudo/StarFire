using UnityEngine;
using DG.Tweening; // Обов'язково додати цей простір імен
using System.Collections;

public class DoTweenPanel : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    public float duration = 0.5f;
    public float delay = 0.3f;
    public bool Hide = false;
    public bool severalTimes = false;
    public int showCount = 0; // Лічильник показів

    private Coroutine severalCoroutine;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void ShowPanel()
    {
        // Ensure the GameObject is active before starting tweens/coroutines
        gameObject.SetActive(true);

        // Kill any existing tweens so we start clean
        canvasGroup.DOKill();
        canvasGroup.alpha = 0f; // Скидаємо в нуль перед стартом

        if (severalTimes && showCount > 0)
        {
            // Stop any previous run to avoid overlapping sequences
            if (severalCoroutine != null)
            {
                StopCoroutine(severalCoroutine);
                severalCoroutine = null;
            }

            if (Hide)
            {
                // Запускаємо приховування панелі після затримки+duration*showCount
                Invoke(nameof(HidePanel), delay + duration * showCount * 1);
            }

            severalCoroutine = StartCoroutine(ShowSeveralTimesCoroutine());
        }
        else
        {
            // Плавно змінює alpha до 1 за вказаний час              (затримка)
            canvasGroup.DOFade(1f, duration).SetUpdate(true).SetDelay(delay);

            if (Hide)
            {
                // Запускаємо приховування панелі після затримки+duration
                Invoke(nameof(HidePanel), delay + duration);
            }
        }
    }

    private IEnumerator ShowSeveralTimesCoroutine()
    {
        for (int i = 0; i < showCount; i++)
        {
            // Ensure clean state
            canvasGroup.DOKill();
            gameObject.SetActive(true);
            canvasGroup.alpha = 0f;

            // Fade in (with delay)
            canvasGroup.DOFade(1f, duration).SetUpdate(true).SetDelay(delay);

            // Wait for fade-in to finish (delay + duration)
            yield return new WaitForSecondsRealtime(delay + duration);

            // Fade out
            canvasGroup.DOFade(0f, duration).SetUpdate(true);

            // Wait for fade-out to finish
            yield return new WaitForSecondsRealtime(duration);

            // After each cycle hide the object
            gameObject.SetActive(false);
        }

        severalCoroutine = null;
    }

    private void HidePanel()
    {
        // Плавно змінює alpha до 0 за вказаний час
        canvasGroup.DOFade(0f, duration).SetUpdate(true).OnComplete(() => gameObject.SetActive(false));
    }
}