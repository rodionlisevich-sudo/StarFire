using UnityEngine;
using TMPro;

public class BostersLabel : MonoBehaviour
{
    public TextMeshProUGUI HelthBoostersCount;
    public TextMeshProUGUI ShootingBoosterCount;
    public TextMeshProUGUI ShieldBoosterCount;


    

    void Update()
    {
        HelthBoostersCount.text =  PlayerPrefs.GetInt("BoosterHealth", 0).ToString();
        ShootingBoosterCount.text =  PlayerPrefs.GetInt("BoosterShooting", 0).ToString();
        ShieldBoosterCount.text = PlayerPrefs.GetInt("BoosterShield", 0).ToString();
    }
}
