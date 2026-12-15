using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WaveGroup
{
    public GameObject enemyPrefab;
    public int count = 5;
    public float spawnInterval = 0.1f;
}

[System.Serializable]
public class Wave
{
    public string waveName = "Wave 1";
    public List<WaveGroup> waveGroups;
    public float delayBeforeNextWave = 5f;
}

public class WaveManager : MonoBehaviour
{
    [Header("Paths (Each path's WP_0 is its spawn point)")]
    public Waypoints[] paths;

    [Header("Wave List")]
    public List<Wave> waves;
    public event System.Action<int, int, string> OnWaveChanged;
    private int currentWaveIndex = 0;
    private int activeCoroutines = 0;

    private void Start()
    {
        if (waves.Count > 0)
        {
            StartCoroutine(StartNextWave());
        }
    }

    private IEnumerator StartNextWave()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) yield break;
        Wave currentWave = waves[currentWaveIndex];
        OnWaveChanged?.Invoke(currentWaveIndex + 1, waves.Count, currentWave.waveName);
        activeCoroutines = currentWave.waveGroups.Count;

        foreach (WaveGroup group in currentWave.waveGroups)
        {
            StartCoroutine(SpawnGroup(group));
            yield return new WaitForSeconds(0.1f);
        }

        while (activeCoroutines > 0)
        {
            yield return null;
        }

        currentWaveIndex++;
        if (currentWaveIndex < waves.Count)
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver) yield break;

            yield return new WaitForSeconds(currentWave.delayBeforeNextWave);
            StartCoroutine(StartNextWave());
        }
        else
        {
            while (GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
            {
                if (GameManager.Instance?.IsGameOver == true) yield break;
                yield return new WaitForSeconds(0.5f);
            }

            if (GameManager.Instance?.IsGameOver == false)
            {
                GameManager.Instance.WinGame();
            }
        }
    }

    private IEnumerator SpawnGroup(WaveGroup group)
    {
        for (int i = 0; i < group.count; i++)
        {
            SpawnEnemy(group.enemyPrefab);
            yield return new WaitForSeconds(group.spawnInterval);
        }

        activeCoroutines--;
    }

    private void SpawnEnemy(GameObject enemyPrefab)
    {
        if (paths == null || paths.Length == 0 || enemyPrefab == null) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        Waypoints chosenPath = paths[Random.Range(0, paths.Length)];
        if (chosenPath == null || chosenPath.points == null || chosenPath.points.Length == 0) return;

        Vector2 randomOffset = Random.insideUnitCircle * 0.3f;
        Vector3 spawnPosition = chosenPath.points[0].position + (Vector3)randomOffset;

        GameObject enemyObj = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        Enemy enemyScript = enemyObj.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.SetPath(chosenPath);
        }
    }
}