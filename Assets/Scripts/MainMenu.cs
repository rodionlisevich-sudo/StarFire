using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement; // Обов'язково для роботи зі сценами

public class MainMenu : MonoBehaviour
{
    // Назва вашої ігрової сцени (перевірте в папці Scenes)(можна підєднати сцену через інспектор Canvas, але я залишив так для зручності)
    public string gameSceneName = "SampleScene";

    int currentLevel = 1; // Поточний рівень гри
    public void LoadLevelSceneWithAnim(int level)
    {
        currentLevel = level;
        gameObject.SetActive(true);
    }


    private void Awake()
    {
        Time.timeScale = 1f; // Переконайтеся, що час гри нормальний при запуску
    }

    public void StartLevel()
    {
        PlayGame(currentLevel);
    }

    public void PlayGame(int level)
    {
        // Завантажує ігрову сцену
        if (level == 1)
        {
            SceneManager.LoadScene("SampleScene");
        }
        else
        {
            SceneManager.LoadScene("Level_" + level);
        }
    }

    public void OpenUpgardes()
    {
        // Завантажує сцену з покращеннями 
        SceneManager.LoadScene("Upgrades");
    }

    public void PlayScoreGame()
    {
        SceneManager.LoadScene("Score");
    }

    public void BackToMenu()
    {
        // Завантажує головне меню
        SceneManager.LoadScene("Menu_Recovery");
    }

    public void StopGame()
    {
        Time.timeScale = 0f; // Зупиняє час гри
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f; // Відновлює час гри
    }

    public void RestartLevel() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f; // Відновлює час гри після перезапуску
    }
}