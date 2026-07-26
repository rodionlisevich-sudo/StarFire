using UnityEngine;
using TMPro; // Для роботи з TextMeshPro

public class ResourcesUI : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI metalText;
    public TextMeshProUGUI expText;

  
    

    void Update()
    {
        // Оновлюємо текст кожного кадру (або можна через метод для оптимізації)
        moneyText.text =  PlayerPrefs.GetInt("Money", 0).ToString();
        metalText.text =  PlayerPrefs.GetInt("Metal", 0).ToString();
        expText.text =  PlayerPrefs.GetInt("Exp", 0).ToString();
    }
}
