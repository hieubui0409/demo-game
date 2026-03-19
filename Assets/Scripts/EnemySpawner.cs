using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public EnemyWave[] enemyWaves;

    private int currentWave = 0;

    void Start()
    {
        SpawnEnemyWave();
    }

    private void SpawnEnemyWave()
    {
        var wave = enemyWaves[currentWave];

        Vector3 startPosition = wave.flyPath[0];

        for (int i = 0; i < wave.numberOfEnemy; i++)
        {
            var enemy = Instantiate(
                wave.enemyPrefab,
                startPosition,
                Quaternion.identity
            );

            var agent = enemy.GetComponent<FlyPathAgent>();
            agent.flyPath = wave.flyPath;
            agent.flySpeed = wave.speed;

            startPosition += wave.formationOffset;
        }

        currentWave++;

        if (currentWave < enemyWaves.Length)
        {
            Invoke(nameof(SpawnEnemyWave), wave.nextWaveDelay);
        }
    }
}