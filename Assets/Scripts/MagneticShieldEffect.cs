using UnityEngine;

public class MagneticShieldEffect : MonoBehaviour
{
    private float ShieldEffectTime = 25f; // Час дії ефекту
    public GameObject ShieldEffect;
    public void ActivateShield(bool ActivatedWithButton)
    {
        if (ActivatedWithButton == false)
        {
            ShieldEffect.SetActive(true); // Активуємо бустер
            Debug.LogWarning("Активовано ефект вогню! Час дії: " + ShieldEffectTime + " секунд.");
        }
        else 
        {
            if (PlayerPrefs.GetInt("BoosterShield", 0) == 0)
            { 
            Debug.LogWarning("Недостатньо щита для активації ефекту щита!");
                return;
            }
            else
            {
                if (ShieldEffect.activeSelf)
                {
                    Debug.LogWarning("Ефект щита вже активований! Час дії: " + ShieldEffectTime + " секунд.");
                    return;
                }
                GameDataManager.BoosterShield -= 1; // Витрачаємо один бустера
                ShieldEffect.SetActive(true); // Активуємо бустер
                Debug.LogWarning("Ефект щита вже активований через кнопку! Час дії: " + ShieldEffectTime + " секунд.");
            }
        }
    }

    private void FixedUpdate()
    {
        if (ShieldEffect.activeSelf)
        {
            ShieldEffectTime -= Time.deltaTime; // Зменшуємо час ефекту
            if (ShieldEffectTime <= 0f)
            {
                ShieldEffect.SetActive(false); // Вимикаємо ефект після закінчення часу
                ShieldEffectTime = 25f; // Скидаємо час для наступного використання
            }
        }
    }
}
