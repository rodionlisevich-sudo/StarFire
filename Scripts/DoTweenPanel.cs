using UnityEngine;
using DG.Tweening; // Обов'язково додати цей простір імен

public class DoTweenPanel : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    public float duration = 0.5f;
    public float delay = 0.3f;
    public bool Hide = false;



    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
       
    }

    public void ShowPanel()
    {

        gameObject.SetActive(true);
        canvasGroup.alpha = 0f; // Скидаємо в нуль перед стартом

        // Плавно змінює alpha до 1 за вказаний час              (затримка)
        canvasGroup.DOFade(1f, duration).SetUpdate(true).SetDelay(delay);

        if (Hide)
            {
                // Запускаємо корутину для приховування панелі після затримки
                Invoke(nameof(HidePanel), delay + duration);
        }
    }

    private void HidePanel()
    {
        // Плавно змінює alpha до 0 за вказаний час
        canvasGroup.DOFade(0f, duration).SetUpdate(true).OnComplete(() => gameObject.SetActive(false));
    }


}
