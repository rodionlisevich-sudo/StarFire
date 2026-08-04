using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public GameObject PauseButton;
    private void Start()
    {
        PauseButton.SetActive(false); // Приховуємо кнопку паузи при запуску
    }
    public void RestartLevel()
    {
        // Отримуємо назву поточної активної сцени і завантажуємо її заново
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);

        Time.timeScale = 1; // Відновлюємо час після перезавантаження сцени
        
    } 
    
    public void BackToMenu()
    {
        // Завантажує головне меню
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1;
    }
}
