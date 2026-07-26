using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public int price = 10; 

    public TextMeshProUGUI[] priceText;
    public TextMeshProUGUI ActionText;

    void Start()
    {
        foreach (var text in priceText)
        {
            text.text = ":" + price.ToString();
        }
    }
    public void BuyWithGameCurrency(int productId) 
    { 
        switch(productId)
        {
            case 0:
                Debug.Log("Purchased Booster Health");
                if (GameDataManager.Metal >= price) 
                { 
                    UpdateActionText("Purchased Booster Health");
                    GameDataManager.Metal -= price;
                    GameDataManager.BoosterHealth += 1;
                    GameDataManager.Save();
                }
                else
                {
                    UpdateActionText("Not enough Metal");
                }
                break;
            case 1:
                Debug.Log("Purchased Booster Shooting");
                if (GameDataManager.Metal >= price) 
                {
                    UpdateActionText("Purchased Booster Shooting");
                    GameDataManager.Metal -= price;
                    GameDataManager.BoosterShooting += 1;
                    GameDataManager.Save();
                }
                else
                {
                    UpdateActionText("Not enough Metal");
                }
                break;
            case 2:
                Debug.Log("Purchased Booster Shield");
                if (GameDataManager.Metal >= price) 
                {
                    UpdateActionText("Purchased Booster Shield");
                    GameDataManager.Metal -= price;
                    GameDataManager.BoosterShield += 1;
                    GameDataManager.Save();
                }
                else
                {
                    UpdateActionText("Not enough Metal");
                }
                break;
            case 3:
                Debug.Log("Purchased money ");
                if (GameDataManager.Metal >= price) 
                { 
                    UpdateActionText("Purchased Money");
                    GameDataManager.Metal -= price;
                    GameDataManager.Money += 5000;
                    GameDataManager.Save();
                }
                else
                {
                    UpdateActionText("Not enough Metal");
                }
                break;
            case 4:
                Debug.Log("Purchased  Experience");
                if (GameDataManager.Metal >= price) 
                { 
                    UpdateActionText("Purchased Experience");
                    GameDataManager.Metal -= price;
                    GameDataManager.Experience += 1500;
                    GameDataManager.Save();
                }
                else
                {
                    UpdateActionText("Not enough Metal");
                }
                break;
        }
    }

    public void UpdateActionText(string Atext) 
    { 
        ActionText.text = Atext;
        ActionText.GetComponent<DoTweenPanel>().ShowPanel();
    }
    
}
