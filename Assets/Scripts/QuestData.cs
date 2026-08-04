using UnityEngine;

[CreateAssetMenu(fileName = "NewQuest", menuName = "Quests/Quest")]
public class QuestData : ScriptableObject
{
    public string questID;         // Унікальний ID (напр. "kill_50")
    public string description;     // Текст: "Знищити 50 ворогів"
    public int goalValue;          // Скільки треба (50)
    public int rewardCoins;        // Нагорода
    public QuestType type;         // Тип (Kills, Levels, Upgrades)
}

public enum QuestType { Kills, Levels, Upgrades }
