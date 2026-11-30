using UnityEngine;

public class EnnemySpawner : MonoBehaviour
{
    public Enemy enemyPrefab = null;
    public float spawnRate = 2.5f;

    private float timer = 0.0f;



    void Update()
    {
        timer += Time.deltaTime;

        if (timer > spawnRate)
        {
            timer -= spawnRate;
            Enemy enemy = Instantiate(enemyPrefab, transform);

        }
    }
}
