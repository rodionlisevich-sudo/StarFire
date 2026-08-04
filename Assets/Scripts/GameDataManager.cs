using UnityEngine;

public static class GameDataManager
{
    // Ресурси
    public static int Money { get => PlayerPrefs.GetInt("Money", 0); set => PlayerPrefs.SetInt("Money", value); }
    public static int Metal { get => PlayerPrefs.GetInt("Metal", 0); set => PlayerPrefs.SetInt("Metal", value); }
    public static int Experience { get => PlayerPrefs.GetInt("Exp", 0); set => PlayerPrefs.SetInt("Exp", value); }

    // Стани зброї (0 - Закрито, 1 - Досліджено, 2 - Побудовано, 3 - Встановлено)
    public static int GetWeaponState(string weaponID) => PlayerPrefs.GetInt(weaponID + "_State", 0);
    public static void SetWeaponState(string weaponID, int state) => PlayerPrefs.SetInt(weaponID + "_State", state);

    // Рівень покращення (для кнопки "Покращити")
    public static int GetWeaponLevel(string weaponID) => PlayerPrefs.GetInt(weaponID + "_Level", 1);
    public static void UpgradeLevel(string id)
    {
        int currentLvl = PlayerPrefs.GetInt(id + "_Level", 1);
        PlayerPrefs.SetInt(id + "_Level", currentLvl + 1);
        PlayerPrefs.Save();
    }

    public static void Save() => PlayerPrefs.Save();


    //Підсилювачі
    public static int BoosterHealth { get => PlayerPrefs.GetInt("BoosterHealth", 0); set => PlayerPrefs.SetInt("BoosterHealth", value); }
    public static int BoosterShooting { get => PlayerPrefs.GetInt("BoosterShooting", 0); set => PlayerPrefs.SetInt("BoosterShooting", value); }
    public static int BoosterShield { get => PlayerPrefs.GetInt("BoosterShield", 0); set => PlayerPrefs.SetInt("BoosterShield", value); }

    //Здоровя
    public static int Health { get => PlayerPrefs.GetInt("Health", 0); set => PlayerPrefs.SetInt("Health", value); }
    //Статистика
    public static int EnemiesDestroyed { get => PlayerPrefs.GetInt("EnemiesDestroyed", 0); set => PlayerPrefs.SetInt("EnemiesDestroyed", value); }
    public static int CoinsReceived { get => PlayerPrefs.GetInt("CoinsReceived", 0); set => PlayerPrefs.SetInt("CoinsReceived", value); }
    public static int ExpReceived { get => PlayerPrefs.GetInt("ExpReceived", 0); set => PlayerPrefs.SetInt("ExpReceived", value); }
    public static int MetalReceived { get => PlayerPrefs.GetInt("MetalReceived", 0); set => PlayerPrefs.SetInt("MetalReceived", value); }

    //Міжсторінкова реклама
    public static int ButtonClicks { get => PlayerPrefs.GetInt("ButtonClicks", 0); set => PlayerPrefs.SetInt("ButtonClicks", value); }
}
