using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HelperSocket : MonoBehaviour
{
    [Header("Налаштування слота")]
    public int socketID; // Унікальний номер (1, 2 або 3)
    public HelperSelection selectionPanelScript; // Посилання на скрипт панелі вибору

    [Header("UI Елементи")]
   // public Image helperIcon;      // Картинка встановленого помічника
    public TextMeshProUGUI levelText; // Текст рівня (напр. "Lvl 1")
    public GameObject upgradeUI;  // Група об'єктів (кнопка покращити), яка з'являється, якщо дрон встановлений
    public TextMeshProUGUI upgradeCostText; // Текст для відображення ціни покращення
    //public TextMeshProUGUI 

    [Header("Спрайти помічників")]
    public Sprite[] helperSprites; // Сюди в інспекторі додайте картинки дронів (ID 1, 2, 20)

    void Start()
    {
        RefreshSocketUI();
        upgradeCostText.text = PlayerPrefs.GetInt("HelperType_" + PlayerPrefs.GetInt("Socket_" + socketID + "_Assigned", 0) + "_Level", 1) * 1000 + "$";
    }

    // Метод, який викликається при натисканні на шестикутник
    public void OnSocketClick()
    {
        // Відкриваємо панель вибору і кажемо їй, який саме сокет ми редагуємо
        selectionPanelScript.OpenSelection(socketID);
    }

    // Оновлення вигляду шестикутника
    public void RefreshSocketUI()
    {

        Debug.Log($"Об'єкт {gameObject.name} (ID: {socketID}) зчитав з пам'яті: " + PlayerPrefs.GetInt("Socket_" + socketID + "_Assigned", 0));


        // Перевіряємо, який тип помічника встановлено в цей сокет (0 - порожньо)
        int assignedHelperID = PlayerPrefs.GetInt("Socket_" + socketID + "_Assigned", 0);

        if (assignedHelperID == 0)
        {
            levelText.text = "";
            upgradeUI.SetActive(false);
        }
        else
        {
            

            int level = PlayerPrefs.GetInt("HelperType_" + assignedHelperID + "_Level", 1);
            levelText.text = "Lvl " + level;

            upgradeUI.SetActive(true);
        }
    }

    // Метод для кнопки "Покращити", яка з'являється в сокеті
    public void UpgradeCurrentHelper()
    {
        int assignedHelperID = PlayerPrefs.GetInt("Socket_" + socketID + "_Assigned", 0);
        if (assignedHelperID == 0) return;

        int currentLevel = PlayerPrefs.GetInt("HelperType_" + assignedHelperID + "_Level", 1);
        int cost = currentLevel * 1000; // Ціна росте з рівнем

        int money = PlayerPrefs.GetInt("Money", 0);
        upgradeCostText.text = cost + "$";
       // PlayerPrefs.SetString("UpgradeCost", cost.ToString());

        if (money >= cost)
        {
            PlayerPrefs.SetInt("Money", money - cost);
            PlayerPrefs.SetInt("HelperType_" + assignedHelperID + "_Level", currentLevel + 1);
            PlayerPrefs.Save();
            RefreshSocketUI();
            Debug.Log("Помічник " + assignedHelperID + " покращений!");
        }
    }
}
