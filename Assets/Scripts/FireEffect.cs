using UnityEngine;

public class FireEffect : MonoBehaviour
{
    public float EffectTime = 5f; // Час дії ефекту
    public GameObject fireEffect; 
    public  void ActivateBooster(bool ActivatedWithButton)
    {
        
        
        if (ActivatedWithButton == false)
        {
            fireEffect.SetActive(true); // Активуємо бустер
            Debug.LogWarning("Активовано ефект вогню! Час дії: " + EffectTime + " секунд.");
        }
        else
        {
            if (PlayerPrefs.GetInt("BoosterShooting", 0) == 0)
            {
                Debug.LogWarning("Недостатньо щита для активації ефекту вогню!");
                return;
            }
            else
            {
                if (fireEffect.activeSelf)
                {
                    Debug.LogWarning("Ефект вогню вже активований! Час дії: " + EffectTime + " секунд.");
                    return;
                }
                GameDataManager.BoosterShooting -= 1; // Витрачаємо один бустера
                fireEffect.SetActive(true); // Активуємо бустер
                
                Debug.LogWarning("Ефект вогню вже активований через кнопку! Час дії: " + EffectTime + " секунд.");
            }
        }  
    }

    private void FixedUpdate()
    {
        if (fireEffect.activeSelf)
        {
            EffectTime -= Time.deltaTime; // Зменшуємо час ефекту
            if (EffectTime <= 0f)
            {
                fireEffect.SetActive(false); // Вимикаємо ефект після закінчення часу
                EffectTime = 5f; // Скидаємо час для наступного використання
            }
        }
    }
}


