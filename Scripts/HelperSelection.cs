using UnityEngine;

using UnityEngine.UI;

public class HelperSelection : MonoBehaviour
{
    public GameObject selectionPanel; // Посилання на саму панель
    public Button[] AddhelperButtons;    // Масив кнопок дронів (3 штуки)

    public Button[] helperButtons; // Ваш масив із 20 кнопок

    private int currentSocketID;      // ID шестикутника, який ми відкрили

    // Метод, який викликає шестикутник (HelperSocket)
    public void OpenSelection(int socketID)
    {
        currentSocketID = socketID;
        selectionPanel.SetActive(true);
        RefreshButtons();

        Debug.Log("Відкрито панель для сокета №" + currentSocketID);
    }

    // Перевіряємо, які дрони є в інвентарі
    void RefreshButtons()
    {
        for (int i = 0; i < AddhelperButtons.Length; i++)
        {
            for (int j = 0; j < helperButtons.Length; j++)
            {
                Debug.Log($"Перевіряємо кнопку {j} для сокета {currentSocketID}");
                int helperID = j + 1;
                int isOwned = PlayerPrefs.GetInt("HelperInventory_" + helperID, 0);
                if (isOwned == 1)
                {
                    // owned: ensure interactable (preserve previous behavior if needed)
                }
                else
                {
                    helperButtons[j].interactable = false;
                    helperButtons[j].image.color = Color.grey;
                }
            }
        }
    }

    // Метод для кнопок вибору (призначається в інспекторі кожній кнопці)
    public void SelectHelper(int helperType)
    {
        ClosePanel();

        // 1. ПЕРЕВІРКА НА ДУБЛІКАТИ:
        for (int i = 1; i <= 3; i++)
        {
            int assignedInOther = PlayerPrefs.GetInt("Socket_" + i + "_Assigned", 0);
            if (assignedInOther == helperType && i != currentSocketID)
            {
                PlayerPrefs.SetInt("Socket_" + i + "_Assigned", 0);
                Debug.Log($"Помічник {helperType} переміщено з сокета {i} у сокет {currentSocketID}");
            }
        }

        // 2. ВСТАНОВЛЕННЯ НА НОВЕ МІСЦЕ:
        PlayerPrefs.SetInt("Socket_" + currentSocketID + "_Assigned", helperType);
        PlayerPrefs.Save();

        // 3. ОНОВЛЕННЯ ВІЗУАЛУ:
        HelperSocket[] allSockets = Object.FindObjectsByType<HelperSocket>(FindObjectsSortMode.None);
        foreach (HelperSocket socket in allSockets)
        {
            socket.RefreshSocketUI();
        }

        // 4. Immediately refresh menu helper display if present
        var menuSpawner = FindObjectOfType<MenuHelperSpawner>();
        if (menuSpawner != null)
        {
            menuSpawner.RefreshMenuHelpers();
        }
        else
        {
            Debug.Log($"HelperSelection: MenuHelperSpawner not found in scene to refresh menu helpers.");
        }
    }

    public void ClosePanel()
    {
        selectionPanel.SetActive(false);
        AddhelperButtons[0].interactable = true;
        AddhelperButtons[1].interactable = true;
        AddhelperButtons[2].interactable = true;
    }
}