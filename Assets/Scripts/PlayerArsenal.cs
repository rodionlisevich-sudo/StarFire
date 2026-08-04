using UnityEngine;

public class PlayerArsenal : MonoBehaviour
{
    public GameObject Gun_R;
    public GameObject Minigan_L;
    public GameObject Minigan_R;

    void Awake()
    {
        //Debug.Log, щоб побачити в консолі, яке число там реально лежить
        int stateL = PlayerPrefs.GetInt("Minigan_L_State", 0);
        int stateR = PlayerPrefs.GetInt("Minigan_R_State", 0);  
        Debug.Log("Стан лівого мінігана: " + stateL); 
        Debug.Log("Стан правого мінігана: " + stateR);


        // ПЕРЕВІРТЕ ЦЕЙ РЯДОК:
        Minigan_L.SetActive(stateL == 3);

        // Перевіряємо стан "Встановлено" (state == 3)
        Gun_R.SetActive(PlayerPrefs.GetInt("Gun_R_State", 0) == 3);
        Minigan_L.SetActive(PlayerPrefs.GetInt("Minigan_L_State", 0) == 3);
        Minigan_R.SetActive(PlayerPrefs.GetInt("Minigan_R_State", 0) == 3);

        Debug.Log("Об'єкт активний у сцені: " + Minigan_L.activeSelf);
    }
}
