using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] Target[] prefabs; //assign Sheep and Wolf prefabs in inspector
    [SerializeField] float spawnInterval = 1.0f;
    [SerializeField] private bool isSpawning;
    public float xRange = 3f;
    public float ySpawnPos = -4f;
    public float zSpawnPos = -0.9f;

    void OnEnable()
    {
        isSpawning = true;
        StartCoroutine(Loop());
    }

    void OnDisable()
    {
        isSpawning = false;
        StopAllCoroutines();
    }
    IEnumerator Loop()
    {
        yield return new WaitForSeconds(1f); //initial delay
        while (isSpawning)
        {
            SpawnRandomTarget();
            yield return new WaitForSeconds(spawnInterval);
        }
    }
    void SpawnRandomTarget()
    {
        var prefab = prefabs[Random.Range(0, prefabs.Length)];
        Target t = Instantiate(prefab, RandomSpawnPos(), Quaternion.identity);
        t.Launch(Vector3.up);

    }
    Vector3 RandomSpawnPos()
    {
        return new Vector3(Random.Range(-xRange, xRange), ySpawnPos, zSpawnPos);
    }

}
