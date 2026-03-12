using UnityEngine;
using System.Collections;

public class UFOSpawner : MonoBehaviour
{
    public GameObject ufoPrefab;
    public float spawnY = 4.5f;
    public float spawnX = -12f;
    public float minTime = 10f;
    public float maxTime = 25f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            // random time is chosen for ufo to spawn
            float waitTime = Random.Range(minTime, maxTime);
            yield return new WaitForSeconds(waitTime);

            // spawns ufo
            Instantiate(ufoPrefab, new Vector3(spawnX, spawnY, 0), Quaternion.identity);
        }
    }
}