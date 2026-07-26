using UnityEngine;
using TMPro;

public class UpgradeHealth : MonoBehaviour
{
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI healthText;

    void Start()
    {
        UpdatePriceText();
    }
    public void TryUpgradeHealth()
    {
        if (GameDataManager.Money >= GameDataManager.Health * 10)
        {
            GameDataManager.Money -= GameDataManager.Health * 10;
            int currentUpgrades = PlayerPrefs.GetInt("UpgradesProgress", 0);
            PlayerPrefs.SetInt("UpgradesProgress", currentUpgrades + 1);
            GameDataManager.Health += 20;
            GameDataManager.Save();
            PlayerPrefs.Save();
            UpdatePriceText();
        }

    }
    public void UpdatePriceText()
    {
        if (GameDataManager.Health == 0)
        {
            priceText.text = "Free";
        }
        else
        {
            priceText.text = (GameDataManager.Health * 10).ToString() + " Coins";
            healthText.text = "Health: " + (GameDataManager.Health + 100).ToString();
        }
    }
}
