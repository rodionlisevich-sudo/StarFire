using UnityEngine;

public class IntersitialAdCounter : MonoBehaviour
{
    public GameObject AdsManager;
   public void IncrementCounter()
    {
        GameDataManager.ButtonClicks++;
        GameDataManager.Save();
        if (GameDataManager.ButtonClicks >= 14)
        {
            // Показать межстраничную рекламу
            ShowInterstitialAd();
            // Сбросить счетчик
            GameDataManager.ButtonClicks = 0;
            GameDataManager.Save();
        }
    }

    
    public void ShowInterstitialAd()
    {
        AdsManager.GetComponent<Interstitial>().ShowAd();
    }
}
