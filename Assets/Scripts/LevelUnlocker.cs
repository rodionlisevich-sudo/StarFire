using UnityEngine;
using UnityEngine.UI;

public class LevelUnlocker : MonoBehaviour
{
    public Button[] levelButtons; // Масив кнопок рівнів

    void Start()
    {
        int unlockedLevels = PlayerPrefs.GetInt("UnlockedLevels", 1); // За замовчуванням відкритий 1 рівень
        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i < unlockedLevels)
            {
                levelButtons[i].interactable = true; // Відкриваємо кнопку
            }
            else
            {
                levelButtons[i].interactable = false; // Закриваємо кнопку
            }
        }
    }
}
