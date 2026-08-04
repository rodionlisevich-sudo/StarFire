using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Runtime.CompilerServices;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public bool isPlayer = false; // Помітка, чи це гравець
    public bool isBoss = false;   // Помітка, чи це бос
    public bool isEnemy = true;  // Помітка, чи це ворог
    public Slider healthSlider; // Перетягніть сюди ваш слайдер в інспекторі
    public TextMeshProUGUI healthText; // Перетягніть сюди ваш текстовий елемент в інспекторі

    public bool isBigEnemy = false; // Позначка, чи це великий ворог
    public bool isMediumEnemy = false; // Позначка, чи це середній ворог

    public GameObject gameOverPanel;
    public GameObject VictoryPanel;

    void Awake()
    {
        // Якщо не позначено вручну — визначаємо по тегу "Player"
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
            Debug.Log("Гравець загинув. Показуємо анімацію.");
            ObjectPooler.Instance.SpawnFromPool("explosionPrefab_Medium", transform.position, Quaternion.identity);

        }

        if (isBoss)
        {
            GameDataManager.Money += Random.Range(100, 200);
            GameDataManager.Experience += 50;
            GameDataManager.Metal += 10;
            GameDataManager.Save();
            Destroy(gameObject);
            ObjectPooler.Instance.SpawnFromPool("explosionPrefab_Boss", transform.position, Quaternion.identity);


        }
        if (isEnemy)
        {
            int currentKills = PlayerPrefs.GetInt("KillsProgress", 0);

            ScoreManager scoreManager = FindObjectOfType<ScoreManager>();

            if (isBigEnemy)
            {
                GameDataManager.Money += Random.Range(10, 50);

                if (Random.value > 0.6f)
                    GameDataManager.Metal += 1;

                    GameDataManager.Experience += Random.Range(3, 9);

                ObjectPooler.Instance.SpawnFromPool("explosionPrefab_Big", transform.position, Quaternion.identity);
            }
            else if (isMediumEnemy)
            {
                GameDataManager.Money += Random.Range(5, 25);

                if (Random.value > 0.9f)
                    GameDataManager.Metal += 1;

                    GameDataManager.Experience += Random.Range(1, 3);

                ObjectPooler.Instance.SpawnFromPool("explosionPrefab_Medium", transform.position, Quaternion.identity);
            }
            else 
            {
                GameDataManager.Money += Random.Range(1, 5);

                if (Random.value > 0.5f)
                    GameDataManager.Experience += Random.Range(1, 3);

                if (Random.value > 0.97f)
                    GameDataManager.Metal += 1;

                ObjectPooler.Instance.SpawnFromPool("explosionPrefab_Small", transform.position, Quaternion.identity);
            }
            scoreManager?.AddScore(3);
            PlayerPrefs.SetInt("KillsProgress", currentKills + 1);
            PlayerPrefs.Save();
            GameDataManager.EnemiesDestroyed += 1;
            GameDataManager.Save();
            gameObject.SetActive(false);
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