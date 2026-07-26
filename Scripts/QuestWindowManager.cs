using UnityEngine;
using System.Collections.Generic;

public class QuestWindowManager : MonoBehaviour
{
    public QuestManager questManager; // Посилання на твій менеджер квестів
    public GameObject questPrefab;    // Префаб, який ми зробили вище
    public Transform container;       // Об'єкт з Vertical Layout Group

    void OnEnable() // Оновлюємо список щоразу, як відкриваємо вікно
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        // Очищуємо старі квести зі списку
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        // Створюємо нові рядки на основі сьогоднішніх квестів
        foreach (QuestData quest in questManager.currentQuests)
        {
            GameObject item = Instantiate(questPrefab, container);
            QuestUIItem uiScript = item.GetComponent<QuestUIItem>();

            // Отримуємо прогрес із PlayerPrefs (напр. "KillsProgress")
            int progress = PlayerPrefs.GetInt(quest.type.ToString() + "Progress", 0);

            uiScript.Setup(quest, progress);
        }
    }
}
