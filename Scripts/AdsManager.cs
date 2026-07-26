using UnityEngine;
using UnityEngine.Advertisements;

public class AdsManager : MonoBehaviour, IUnityAdsInitializationListener
{
    [SerializeField] string _androidGameId = "Ваш_ID_тут";
    [SerializeField] bool _testMode = true; // Вимкніть перед релізом!

    void Awake()
    {
        Advertisement.Initialize(_androidGameId, _testMode, this);
       // PlayerPrefs.DeleteAll(); // Видаляємо всі збережені дані (для тестування)
    }

    public void OnInitializationComplete() { Debug.Log("Unity Ads Initialized."); }
    public void OnInitializationFailed(UnityAdsInitializationError error, string message) { }
}
