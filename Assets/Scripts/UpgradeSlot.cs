using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeSlot : MonoBehaviour
{
    public string weaponID; // Наприклад: "Minigun_L", "Minigun_R", "ExtraGun"
    public TextMeshProUGUI buttonText; 
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI damageText;


    void Start() => RefreshUI();

    private void Awake()
    {
        GameDataManager.SetWeaponState("StockGun", 3);
        //PlayerPrefs.DeleteAll();
        AutoShooting autoShooting = gameObject.AddComponent<AutoShooting>();
        int WeponDamage = autoShooting.WeaponDamage;
        int damagePerLevel = autoShooting.damagePerLevel;
        DamageText(WeponDamage, damagePerLevel);

    }

    public void DamageText(int WeaponDamage, int damagePerLevel) 
    {
        // 3. Зчитуємо рівень прокачки саме для цієї гармати
        int currentlvl = PlayerPrefs.GetInt(weaponID + "_Level", 0);
        Debug.Log(weaponID + " поточний рівень: " + currentlvl);

        // 4. Розраховуємо та ПЕРЕЗАПИСУЄМО шкоду (важливо, бо в пулі могла лишитися стара шкода)
        int finalDamage = WeaponDamage + (currentlvl * damagePerLevel);
        damageText.text = $"Damage: {finalDamage}";
    }


    public void OnButtonClick()
    {
        int state = GameDataManager.GetWeaponState(weaponID);

        switch (state)
        {
            case 0: TryResearch(); break;
            case 1: TryBuild(); break;
            case 2: TryInstall(); break;
            case 3: TryUpgrade(); break;
        }
        RefreshUI();
    }

    

    void TryResearch()
    {
        if (GameDataManager.Experience >= 500)
        { // Ціна дослідження
            GameDataManager.Experience -= 500;
            GameDataManager.SetWeaponState(weaponID, 1);
        }
    }

    void TryBuild()
    {
        if (GameDataManager.Metal >= 1 && GameDataManager.Money >= 1000)
        {
            GameDataManager.Metal -= 1;
            GameDataManager.Money -= 1000;
            GameDataManager.SetWeaponState(weaponID, 2);
        }
    }

    void TryInstall()
    {
        // Просто перемикаємо в стан "Встановлено"
        GameDataManager.SetWeaponState(weaponID, 3);
    }

    void TryUpgrade()
    {
        // Розрахунок ціни (наприклад, 500 * поточний рівень)
        int currentLvl = PlayerPrefs.GetInt(weaponID + "_Level", 1);
        int cost = currentLvl * 500;

        if (GameDataManager.Money >= cost)
        {
            GameDataManager.Money -= cost;
            // Викликаємо наш універсальний метод
            GameDataManager.UpgradeLevel(weaponID);
            Debug.Log(weaponID + " покращено до рівня " + (currentLvl + 1));
            int currentUpgrades = PlayerPrefs.GetInt("UpgradesProgress", 0);
            PlayerPrefs.SetInt("UpgradesProgress", currentUpgrades + 1);
        }
    }

    void RefreshUI()
    {
        int state = GameDataManager.GetWeaponState(weaponID);
        int level = GameDataManager.GetWeaponLevel(weaponID);

        if (state == 0) { buttonText.text = "To investigate";priceText.text = "500EXP"; statusText.text = "Blocked"; }
        else if (state == 1) { buttonText.text = "Build"; priceText.text = "1 Gold, 1000$"; statusText.text = "Researched"; }
        else if (state == 2) { buttonText.text = "Install"; priceText.text = ""; statusText.text = "In Stock"; }
        else if (state == 3) { buttonText.text = "Upgrade"; priceText.text = $"{level * 500}$"; statusText.text = "Installed"; }

        GameDataManager.Save();
    }

   
}
