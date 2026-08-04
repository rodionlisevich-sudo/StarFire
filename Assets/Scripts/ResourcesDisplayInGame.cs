using UnityEngine;
using TMPro;

public class InGameUI : MonoBehaviour
{
    //In Game display
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI metalText;
    public TextMeshProUGUI expText;
    //Game Over results
    public TextMeshProUGUI ReceivedMoneyText;/* x2 */ public TextMeshProUGUI ReceivedMoneyTextX2;
    public TextMeshProUGUI ReceivedMetalText;/* x2 */ public TextMeshProUGUI ReceivedMetalTextX2;
    public TextMeshProUGUI ReceivedExpText;/* x2 */ public TextMeshProUGUI ReceivedExpTextX2;
    //Victory results
    public TextMeshProUGUI VinReceivedMoneyText;/* x2 */ public TextMeshProUGUI VinReceivedMoneyTextX2;
    public TextMeshProUGUI VinReceivedMetalText;/* x2 */ public TextMeshProUGUI VinReceivedMetalTextX2;
    public TextMeshProUGUI VinReceivedExpText;/* x2 */ public TextMeshProUGUI VinReceivedExpTextX2;
    //Це скор чи кампаігн
    public bool isScore = true;

    private int money;
    private int moneydsisplay;
    private int metal;
    private int metaldisplay;
    private int exp;
    private int expdisplay;

    private bool Finished = false;
    void Start()
    {
        money = PlayerPrefs.GetInt("Money", 0);
        metal = PlayerPrefs.GetInt("Metal", 0);
        exp = PlayerPrefs.GetInt("Exp", 0);

    }

    void Update()
    {
        if (Finished)
         return;

        moneydsisplay = PlayerPrefs.GetInt("Money", 0) - money;
        moneyText.text = moneydsisplay.ToString();
        ReceivedMoneyText.text = moneydsisplay.ToString();
        ReceivedMoneyTextX2.text = (moneydsisplay * 2).ToString();

        metaldisplay = PlayerPrefs.GetInt("Metal", 0) - metal;
        metalText.text = metaldisplay.ToString();
        ReceivedMetalText.text = metaldisplay.ToString();
        ReceivedMetalTextX2.text = (metaldisplay * 2).ToString();

        expdisplay = PlayerPrefs.GetInt("Exp", 0) - exp;
        expText.text = expdisplay.ToString();
        ReceivedExpText.text = expdisplay.ToString();
        ReceivedExpTextX2.text = (expdisplay * 2).ToString();

        if (!isScore)
            {
                VinReceivedMoneyText.text = moneydsisplay.ToString();
                VinReceivedMoneyTextX2.text = (moneydsisplay * 2).ToString();
    
                VinReceivedMetalText.text = metaldisplay.ToString();
                VinReceivedMetalTextX2.text = (metaldisplay * 2).ToString();
    
                VinReceivedExpText.text = expdisplay.ToString();
                VinReceivedExpTextX2.text = (expdisplay * 2).ToString();
        }
    }

    

    public void X2() 
    { 
        Finished = true;
        ReceivedMoneyText.text = "";
        ReceivedMetalText.text = "";
        ReceivedExpText.text = "";

        if (!isScore)
        {
            VinReceivedExpText.text = "";
            VinReceivedMetalText.text = "";
            VinReceivedMoneyText.text = "";
        }
            GameDataManager.Money += moneydsisplay;
            GameDataManager.Metal += metaldisplay;
            GameDataManager.Experience += expdisplay;
            GameDataManager.Save();
        
    }
}
