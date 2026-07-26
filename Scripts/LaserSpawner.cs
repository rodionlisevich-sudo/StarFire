using UnityEngine;

public class LaserSpawner : MonoBehaviour
{
    public string laserPoolTag = "SideLaser";
    public float spawnInterval = 5f;
    private float nextSpawnTime;

    void Update()
    {
        if (Time.timeSinceLevelLoad >= nextSpawnTime)
        {
            SpawnLaser();
            nextSpawnTime = Time.timeSinceLevelLoad + spawnInterval;
        }
    }

    void SpawnLaser()
    {
        // Випадкова сторона: 0 - зліва, 1 - справа
        bool isLeft = Random.value > 0.5f;
        float xPos = isLeft ? -10f : 10f; // Координати за межами екрана
        float yPos = Random.Range(-4f, 4f); // Випадкова висота

        Vector3 start = new Vector3(xPos, yPos, 0);
        Vector3 end = new Vector3(-xPos, Random.Range(-4f, 4f), 0); // Стріляє в протилежний бік

        GameObject laserObj = ObjectPooler.Instance.SpawnFromPool(laserPoolTag, start, Quaternion.identity);
        if (laserObj != null)
        {
            laserObj.GetComponent<SideLaser>().FireLaser(start, end);
        }
    }
}
