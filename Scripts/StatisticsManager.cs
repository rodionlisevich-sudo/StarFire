using UnityEngine;
using TMPro;

public class StatisticsManager : MonoBehaviour
{
    public TextMeshProUGUI DestoyedEnemiesText;
    public TextMeshProUGUI CoinsReceivedText;
    public TextMeshProUGUI ExperienceReceivedText;
    public TextMeshProUGUI MetalReceivedText;


    void Update()
    {
        DestoyedEnemiesText.text = "Destoyed Enemies: " +  PlayerPrefs.GetInt("EnemiesDestroyed", 0).ToString();
        CoinsReceivedText.text = "Coins Received: " + PlayerPrefs.GetInt("CoinsReceived", 0).ToString();
        ExperienceReceivedText.text = "Experience Received: " + PlayerPrefs.GetInt("ExpReceived", 0).ToString();
        MetalReceivedText.text = "Metal Received: " + PlayerPrefs.GetInt("MetalReceived", 0).ToString();


        if (GameDataManager.CoinsReceived < GameDataManager.Money) 
        {
            GameDataManager.CoinsReceived = GameDataManager.Money;
        }
        if (GameDataManager.ExpReceived < GameDataManager.Experience)
        { 
        GameDataManager.ExpReceived = GameDataManager.Experience;
        }
        if(GameDataManager.MetalReceived < GameDataManager.Metal)
        {
                GameDataManager.MetalReceived = GameDataManager.Metal;
        }
    }
}
