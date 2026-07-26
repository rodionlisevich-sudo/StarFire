using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public float spawnRate = 2f;   // Інтервал появи
    public float spawnRate2 = 10f;  // Інтервал появи другого типу астероїда
    public float spawnRate3 = 15f;  // Інтервал появи ворога який стріляє
    public float spawnRate4 = 20f;  // Інтервал появи ворога який стріляє з 50 секунди
    public float spawnRate5 = 25f;  // Інтервал появи ворога який стріляє з 100 секунди
 
    private float nextSpawnTime;
    private float nextSpawnTime2;
    private float nextSpawnTime3;
    private float nextSpawnTime4;
    private float nextSpawnTime5;

    public float minSpawnRate1 = 1f;      // Максимальна швидкість 
    public float minSpawnRate2 = 5f;      // Максимальна швидкість другого типу астероїда
    public float minSpawnRate3 = 10f;     // Максимальна швидкість ворога який стріляє
    public float minSpawnRate4 = 15f;     // Максимальна швидкість ворога який стріляє з 50 секунди
    public float minSpawnRate5 = 20f;     // Максимальна швидкість ворога який стріляє з 100 секунди


    public float difficultySpike = 0.05f;  // На скільки зменшувати інтервал при кожній появі

    private float screenLimitX;

    void Start()
    {
        // Вираховуємо горизонтальну межу екрана
        float distance = Mathf.Abs(Camera.main.transform.position.z);
        screenLimitX = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, distance)).x;
    }

    void FixedUpdate()
    {
            if (Time.timeSinceLevelLoad >= nextSpawnTime)
            {
                UniversalEnemySpawner("EnemyAsteroid1");
                //зменюємо інтервал появи першого типу астероїда 
                IncreaseDifficulty1();
                nextSpawnTime = Time.timeSinceLevelLoad + spawnRate;
            }
            if (Time.timeSinceLevelLoad >= nextSpawnTime2)
            {
                UniversalEnemySpawner("EnemyAsteroid2");
                //зменюємо інтервал появи другого типу астероїда
                IncreaseDifficulty2();
                nextSpawnTime2 = Time.timeSinceLevelLoad + spawnRate2;
            }
            if (Time.timeSinceLevelLoad >= nextSpawnTime3)
            {
                UniversalEnemySpawner("EnemyShip1");
                //зменюємо інтервал появи ворога який стріляє
                IncreaseDifficulty3();
                nextSpawnTime3 = Time.timeSinceLevelLoad + spawnRate3;
            }
            if (Time.timeSinceLevelLoad >= 35)
            {
                if (Time.timeSinceLevelLoad >= nextSpawnTime4)
                {
                    UniversalEnemySpawner("EnemyShip2");
                    //зменюємо інтервал появи ворога який стріляє з 50 секунди
                    IncreaseDifficulty4();
                    nextSpawnTime4 = Time.timeSinceLevelLoad + spawnRate4;
                }
            }
            if (Time.timeSinceLevelLoad >= 70)
            {
                if (Time.timeSinceLevelLoad >= nextSpawnTime5)
                {
                    UniversalEnemySpawner("EnemyShip3");
                    //зменюємо інтервал появи ворога який стріляє з 100 секунди
                    IncreaseDifficulty5();
                    nextSpawnTime5 = Time.timeSinceLevelLoad + spawnRate5;
                }
            }
    }
   

    void UniversalEnemySpawner(string enemyName) 
    { 
        // Випадкова позиція по X
        float randomX = Random.Range(-screenLimitX + 0.5f, screenLimitX - 0.5f);
        Vector3 spawnPos = new Vector3(randomX, 11f, 0f);

        ObjectPooler.Instance.SpawnFromPool(enemyName, spawnPos, Quaternion.identity);
    }
    
    void IncreaseDifficulty1()//1                                           Це все треба оптимізувати, бо дуже багато повторів коду
    {
        if (spawnRate > minSpawnRate1)
        {
            spawnRate -= difficultySpike;
            spawnRate = Mathf.Max(spawnRate, minSpawnRate1);
        }
    }
    void IncreaseDifficulty2()//2
    {
        if (spawnRate2 > minSpawnRate2)
        {                                                                      
            spawnRate2 -= difficultySpike;
            spawnRate2 = Mathf.Max(spawnRate2, minSpawnRate2);
        }
    }
    void IncreaseDifficulty3()//3
    {
        if (spawnRate3 > minSpawnRate3)
        {
            spawnRate3 -= difficultySpike;
            spawnRate3 = Mathf.Max(spawnRate3, minSpawnRate3);
        }
    }
    void IncreaseDifficulty4()//4
    {
        if (spawnRate4 > minSpawnRate4)
        {
            spawnRate4 -= difficultySpike;
            spawnRate4 = Mathf.Max(spawnRate4, minSpawnRate4);
        }
    }
    void IncreaseDifficulty5()//5
    {
        if (spawnRate5 > minSpawnRate5)
        {
            spawnRate5 -= difficultySpike;
            spawnRate5 = Mathf.Max(spawnRate5, minSpawnRate5);
        }
    }
}  
