using UnityEngine;
using System;
using System.Collections.Generic;

public class QuestManager : MonoBehaviour
{
    public List<QuestData> allQuests;      // Всі можливі квести (закинь сюди всі SO)
    public List<QuestData> currentQuests;  // Квести на сьогодні
    private string lastQuestsKey = "LastQuestIDs";

    void Start()
    {
        CheckAndRefreshQuests();
    }

    void CheckAndRefreshQuests()
    {
        string lastTimeStr = PlayerPrefs.GetString("LastQuestRefresh", string.Empty);

        if (string.IsNullOrEmpty(lastTimeStr))
        {
            RefreshQuests();
        }
        else
        {
            DateTime lastTime = DateTime.Parse(lastTimeStr);
            if ((DateTime.Now - lastTime).TotalHours >= 24)
            {
                RefreshQuests();
            }
            else
            {
                LoadCurrentQuests();
            }
        }
    }

    void RefreshQuests()
    {
        List<QuestData> newSelection = new List<QuestData>();
        string previousIDs = PlayerPrefs.GetString(lastQuestsKey, ""); // IDs квестів, що були вчора

        // Логіка вибору: беремо випадкові, яких не було вчора
        while (newSelection.Count < 3) // Припустимо, даємо 3 квести на день
        {
            QuestData randomQuest = allQuests[UnityEngine.Random.Range(0, allQuests.Count)];
            if (!previousIDs.Contains(randomQuest.questID) && !newSelection.Contains(randomQuest))
            {
                newSelection.Add(randomQuest);
            }
        }

        // Зберігаємо нові ID як "вчорашні" для наступного разу
        string currentIDs = "";
        foreach (var q in newSelection) currentIDs += q.questID + ",";

        PlayerPrefs.SetString(lastQuestsKey, currentIDs);
        PlayerPrefs.SetString("LastQuestRefresh", DateTime.Now.ToString());
        PlayerPrefs.SetInt("KillsProgress", 0); // Скидаємо прогрес
        PlayerPrefs.SetInt("UpgradesProgress", 0);// Скидаємо прогрес
        PlayerPrefs.SetInt("LevelsProgress", 0);// Скидаємо прогрес
        PlayerPrefs.Save();

        currentQuests = newSelection;
    }

    void LoadCurrentQuests()
    {
        string currentIDs = PlayerPrefs.GetString(lastQuestsKey, "");
        string[] ids = currentIDs.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        currentQuests = new List<QuestData>();
        foreach (string id in ids)
        {
            QuestData quest = allQuests.Find(q => q.questID == id);
            if (quest != null)
            {
                currentQuests.Add(quest);
            }
        }
    }
}
