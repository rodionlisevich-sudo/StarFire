using UnityEngine;

public class ShieldHealth : MonoBehaviour
{
    public int shieldHealth = 500;
    public int maxShieldHealth;

    void Start()
    {
        maxShieldHealth = shieldHealth; // «бер≥гаЇмо максимальне значенн€ здоров'€ щита
    }

    public void TakeDamage(int damage)
    {
        maxShieldHealth -= damage;
        Debug.Log(gameObject.name + " отримав шкоду. Shield HP: " + maxShieldHealth);
        if (maxShieldHealth <= 0)
        {
            gameObject.SetActive(false); // ƒеактивуЇмо щит
            Debug.Log(gameObject.name + " щит зруйновано!");
            maxShieldHealth = shieldHealth;
        }
    }
}
