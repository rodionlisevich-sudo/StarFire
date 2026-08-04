using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static SpawnManager;

public class SpawnManager : MonoBehaviour
{
    public int currentLevel; // Поточний рівень, який можна встановити в інспекторі
    public TextMeshProUGUI waveAlarmText;  // UI для отображения названия текущей волны (опционально)
    // Типи умов для спавну наступної хвилі
    public enum SpawnCondition { Timer, AllEnemiesDead }
    public GameObject VictoryPanel; // Сюди перетягни панель перемоги в інспекторі
    public GameObject BossAlert;
    public GameObject PlayerShip;


    private bool isVictory = false;

    [System.Serializable]
    public struct Wave
    {
        public string waveName;
        public string EnemyPrefabName; // Назва префаба для ObjectPooler
        public EnemyPath path;
        public FormationManager formation;
        public int count;
        public float spawnDelay;

        [Header("Умова наступної хвилі")]
        public SpawnCondition condition;
        public float timeBeforeNextWave; // Використовується як таймер АБО як додаткова пауза після смерті всіх

        public float timeAfterNextWave;
    }

    public List<Wave> waves;
    public int enemiesToSpawn = 5; // fallback if wave.count == 0

    // Список ворогів, яких ми відслідковуємо в поточній хвилі.
    // Вороги можуть бути деактивовані (SetActive(false)), тому IsWaveCleared враховує це.
    private readonly List<GameObject> activeEnemies = new List<GameObject>();

    void Start()
    {
        StartCoroutine(SpawnAllWaves());
    }

    IEnumerator SpawnAllWaves()
    {
        foreach (Wave wave in waves)
        {
            activeEnemies.Clear(); // Очищуємо список для нової хвилі

            if (wave.EnemyPrefabName == null)
            {
                Debug.LogError($"SpawnManager: wave '{wave.waveName}' has no enemyPrefab assigned. Skipping wave.");
                continue;
            }

            if (wave.path == null)
            {
                Debug.LogError($"SpawnManager: wave '{wave.waveName}' has no path assigned. Skipping wave.");
                continue;
            }

            if (wave.formation == null)
            {
                Debug.LogWarning($"SpawnManager: wave '{wave.waveName}' has no formation assigned. Enemies will still spawn.");
            }

            int spawnCount = wave.count > 0 ? wave.count : enemiesToSpawn;
                Debug.Log($"SpawnManager: Starting wave '{wave.waveName}' with {spawnCount} enemies. Condition for next wave: {wave.condition}, time before next wave: {wave.timeBeforeNextWave} seconds.");

            if (waveAlarmText != null)
            {
                waveAlarmText.GetComponent<DoTweenPanel>().ShowPanel();
                waveAlarmText.text = wave.waveName;
                if (wave.waveName == "Boss")
                {
                    waveAlarmText.text = "";

                    if (BossAlert != null)
                        BossAlert.GetComponent<DoTweenPanel>().ShowPanel();
                }
            }
            else
            {
                Debug.LogWarning("SpawnManager: waveAlarmText is not assigned in the inspector. Cannot display wave names.");
            }
            // Чекаємо просто по таймеру
            if (wave.timeAfterNextWave > 0f)
                yield return new WaitForSeconds(wave.timeAfterNextWave);

            for (int i = 0; i < spawnCount; i++)
            {
                // Choose spawn position: first waypoint if present, otherwise path transform position
                Vector3 spawnPos = (wave.path.waypoints != null && wave.path.waypoints.Count > 0)
                    ? wave.path.waypoints[0].position
                    : wave.path.transform.position;

                //GameObject enemyInstance = Instantiate(wave.enemyPrefab, spawnPos, Quaternion.identity);
                GameObject enemyInstance = ObjectPooler.Instance.SpawnFromPool(wave.EnemyPrefabName, spawnPos, Quaternion.identity);
                if (enemyInstance == null)
                {
                    Debug.LogError("SpawnManager: Instantiate returned null for " + wave.EnemyPrefabName);
                }
                else
                {
                    Debug.Log($"SpawnManager: Spawned '{enemyInstance.name}' for wave '{wave.waveName}' at position {spawnPos}.");
                    // Track for wave-clear detection (avoid duplicates)
                    if (!activeEnemies.Contains(enemyInstance))
                        activeEnemies.Add(enemyInstance);

                    // Set up SmartEnemy component on the spawned instance
                    var enemyScript = enemyInstance.GetComponent<SmartEnemy>();
                    if (enemyScript != null)
                    {
                        enemyScript.formation = wave.formation;
                        enemyScript.pathScript = wave.path;
                        enemyScript.myIndexInFormation = i;
                    }
                    else
                    {
                        Debug.LogWarning($"SpawnManager: spawned object '{enemyInstance.name}' has no SmartEnemy component.");
                    }
                }

                if (wave.spawnDelay > 0f)
                    yield return new WaitForSeconds(wave.spawnDelay);
                else
                    yield return null; // yield a frame to avoid freezing if delay is zero
            }

            // 2. Очікування наступної хвилі
            if (wave.condition == SpawnCondition.Timer)
            {
                // Чекаємо просто по таймеру
                if (wave.timeBeforeNextWave > 0f)
                    yield return new WaitForSeconds(wave.timeBeforeNextWave);
            }
            else if (wave.condition == SpawnCondition.AllEnemiesDead)
            {
                // Чекаємо, поки список активних ворогів не стане порожнім
                yield return new WaitUntil(() => IsWaveCleared());

                // Додаткова невелика пауза після перемоги (за бажанням)
                if (wave.timeBeforeNextWave > 0f)
                    yield return new WaitForSeconds(wave.timeBeforeNextWave);
            }
        }

         if (VictoryPanel != null)
         {
            PlayerShip.GetComponent<SpaceShipController>().enabled = false; // Disable player controls

                yield return new WaitForSeconds(1);

            isVictory = true; // Set victory flag to true

            VictoryPanel.GetComponent<DoTweenPanel>().ShowPanel();
              VictoryPanel.GetComponent<ResultsPanel_Shower>().Show();

              UnlockNextLevel(currentLevel);

        }
         else
         {
              Debug.LogError("SpawnManager: VictoryPanel is not assigned in the inspector. Cannot show victory screen.");
        }
    }

    bool IsWaveCleared()
    {
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            var go = activeEnemies[i];

            // Якщо об'єкт знищено (null) або деактивований в ієрархії — вважаємо його "мертвим" і видаляємо з треку
            if (go == null || !go.activeInHierarchy)
            {
                activeEnemies.RemoveAt(i);
            }
        }
        return activeEnemies.Count == 0;
    }

    public void UnlockNextLevel(int currentLevel)
    {
        int levels = 10;
        int unlockedLevels = PlayerPrefs.GetInt("UnlockedLevels", 1);
        if (unlockedLevels < levels && currentLevel == unlockedLevels)
        {
            unlockedLevels++;
            PlayerPrefs.SetInt("UnlockedLevels", unlockedLevels);
            PlayerPrefs.SetInt("LevelsProgress", unlockedLevels);
            PlayerPrefs.Save();

        }
    }

    private void FixedUpdate()
    {
        if(isVictory)
        PlayerShip.transform.Translate(Vector2.up * 15f * Time.deltaTime);
    }
}