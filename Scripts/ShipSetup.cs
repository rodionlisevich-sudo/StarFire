using UnityEngine;

public class ShipSetup : MonoBehaviour
{
    public GameObject Gun_R;
    public GameObject Minigan_L;
    public GameObject Minigan_R;

    void Start()
    {
        // Вмикаємо тільки ті гармати, стан яких "3" (Встановлено)
        Gun_R.SetActive(GameDataManager.GetWeaponState("Gun_R") >= 3);
        Minigan_L.SetActive(GameDataManager.GetWeaponState("Minigan_L") >= 3);
        Minigan_R.SetActive(GameDataManager.GetWeaponState("Minigan_R") >= 3);

        // Також можна передати рівень покращення в скрипт стрільби
        //int dmgBonus = GameDataManager.GetWeaponLevel("ExtraGun") * 5;
        // Apply damage bonus...
    }
}
