using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Runtime.CompilerServices;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public bool isPlayer = false; // ѕом≥тка, чи це гравець
    public bool isBoss = false;   // ѕом≥тка, чи це бос
    public bool isEnemy = true;  // ѕом≥тка, чи це ворог
    public Slider healthSlider; // ѕерет€гн≥ть сюди ваш слайдер в ≥нспектор≥
    public TextMeshProUGUI healthText; // ѕерет€гн≥ть сюди ваш текстовий елемент в ≥нспектор≥

    public GameObject gameOverPanel;
    public GameObject VictoryPanel;

    void Awake()
    {
        // якщо не позначено вручну Ч визначаЇмо по тегу "Player"
        if (!isPlayer && CompareTag("Player"))
            isPlayer = true;

        if (isPlayer)
        {
            int bonusHealth = PlayerPrefs.GetInt("Health", 0);
            int effectiveMax = maxHealth + bonusHealth;
            currentHealth = effectiveMax;

            if (healthText != null)
                healthText.text = $" {currentHealth}/{effectiveMax}";

            if (healthSlider != null)
            {
                healthSlider.maxValue = effectiveMax;
                healthSlider.value = currentHealth;
            }
        }
        else
        {
            currentHealth = maxHealth;

            if (healthSlider != null)
            {
                healthSlider.maxValue = maxHealth;
                healthSlider.value = currentHealth;
            }

            if (healthText != null)
                healthText.text = $"{currentHealth}/{maxHealth}";
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(gameObject.name + " отримав шкоду. HP: " + currentHealth);

        if (isPlayer && healthSlider != null)
        {
            healthSlider.value = currentHealth;
            int effectiveMax = maxHealth + PlayerPrefs.GetInt("Health", 0);
            if (healthText != null)
                healthText.text = $"{currentHealth}/{effectiveMax}";
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void AddHealth(int health)
    {
        currentHealth += health;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        if (isPlayer && healthSlider != null)
            healthSlider.value = currentHealth;
    }

    public void AddHealthBooster(int health)
    {
        Debug.Log($"AddHealthBooster called on '{gameObject.name}' with health={health}. BoosterHealth={PlayerPrefs.GetInt("BoosterHealth", 0)}");
        if (PlayerPrefs.GetInt("BoosterHealth", 0) == 0)
            return;
        int effectiveMax = maxHealth + PlayerPrefs.GetInt("Health", 0);

        if (currentHealth >= maxHealth + PlayerPrefs.GetInt("Health", 0))
            return;

        GameDataManager.BoosterHealth -= 1;
        currentHealth += health;
        if (currentHealth > maxHealth + PlayerPrefs.GetInt("Health", 0)) currentHealth = maxHealth + PlayerPrefs.GetInt("Health", 0);

        if (isPlayer && healthSlider != null)
            healthSlider.value = currentHealth;

        if (healthText != null)
            healthText.text = $"{currentHealth}/{effectiveMax}";
    }

    void Die()
    {
        if (isPlayer)
        {
            Time.timeScale = 0f;
            if (gameOverPanel != null)
                gameOverPanel.GetComponent<DoTweenPanel>().ShowPanel();
            gameOverPanel.GetComponent<ResultsPanel_Shower>().Show();
        }

        if (isBoss)
        {
            GameDataManager.Money += Random.Range(100, 200);
            GameDataManager.Experience += 50;
            GameDataManager.Metal += 10;
            GameDataManager.Save();
            Destroy(gameObject);

            
        }
        if (isEnemy)
        {
            GameDataManager.Money += Random.Range(1, 5);
            if (Random.value > 0.5f)
                GameDataManager.Experience += Random.Range(1, 3);
            GameDataManager.EnemiesDestroyed += 1;

            int currentKills = PlayerPrefs.GetInt("KillsProgress", 0);
            PlayerPrefs.SetInt("KillsProgress", currentKills + 1);
            PlayerPrefs.Save();

            if (Random.value > 0.97f)
                GameDataManager.Metal += 1;

            GameDataManager.Save();
            gameObject.SetActive(false);

            
                ObjectPooler.Instance.SpawnFromPool("explosionPrefab", transform.position, Quaternion.identity);
        }
    }

    public void Renaissance()
    {
        Debug.Log($"Health.Renaissance called on '{gameObject.name}'. isPlayer={isPlayer}");
     
        MagneticShieldEffect magneticShieldEffect = GetComponent<MagneticShieldEffect>();

        if (magneticShieldEffect != null)
        {
            magneticShieldEffect.ActivateShield(false);
        }

        int effectiveMax = maxHealth + PlayerPrefs.GetInt("Health", 0);
        currentHealth = effectiveMax;

        if (isPlayer)
        {
            Time.timeScale = 1f;

            if (healthSlider != null)
            {
                healthSlider.maxValue = effectiveMax;
                healthSlider.value = currentHealth;
            }

            if (healthText != null)
                healthText.text = $"{currentHealth}/{effectiveMax}";

            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

        }
    }
}