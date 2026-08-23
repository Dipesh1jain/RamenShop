using UnityEngine;
using System.Collections;

public class TargetSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject standardTargetPrefab;
    [SerializeField] private GameObject bombPrefab;

    [Header("Current Dynamic Parameters")]
    [SerializeField] private float baseSpawnInterval = 1.3f;
    [SerializeField] private float baseGlideSpeed = 4.0f;
    [SerializeField] private float bombChance = 0.10f;

    [Header("Spawn Boundaries")]
    [SerializeField] private Vector2 xRange = new Vector2(-6f, 6f);
    [SerializeField] private Vector2 yRange = new Vector2(-2.5f, 3.5f);

    private float currentInterval;
    private float currentSpeed;

    private void Start()
    {
        currentInterval = baseSpawnInterval;
        currentSpeed = baseGlideSpeed;
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            if (GameManager.Instance != null && !GameManager.Instance.isGameOver)
            {
                SpawnTargetEntity();
            }
            yield return new WaitForSeconds(currentInterval);
        }
    }

    private void SpawnTargetEntity()
    {
        bool spawnBomb = (bombPrefab != null) && (Random.value < bombChance);
        GameObject prefabToSpawn = spawnBomb ? bombPrefab : standardTargetPrefab;

        if (prefabToSpawn == null) return;

        bool isGlider = Random.value > 0.4f;

        if (isGlider)
        {
            bool fromLeft = Random.value > 0.5f;
            float startX = fromLeft ? xRange.x - 2f : xRange.y + 2f;
            float targetY = Random.Range(yRange.x, yRange.y);
            float dir = fromLeft ? 1f : -1f;

            GameObject obj = Instantiate(prefabToSpawn, new Vector3(startX, targetY, 0f), Quaternion.identity);
            StartCoroutine(GlideRoutine(obj, dir, currentSpeed));
        }
        else
        {
            float posX = Random.Range(xRange.x, xRange.y);
            float posY = Random.Range(yRange.x, yRange.y);

            GameObject obj = Instantiate(prefabToSpawn, new Vector3(posX, posY, 0f), Quaternion.identity);
            Destroy(obj, 2.5f);
        }
    }

    private IEnumerator GlideRoutine(GameObject obj, float dir, float speed)
    {
        float timer = 0f;
        while (obj != null && timer < 5.0f)
        {
            obj.transform.position += Vector3.right * dir * speed * Time.deltaTime;
            timer += Time.deltaTime;
            yield return null;
        }

        if (obj != null) Destroy(obj);
    }

    public void ApplyDifficultyVector(float spawnRateMultiplier, float speedMultiplier, float bombProbability)
    {
        currentInterval = Mathf.Clamp(baseSpawnInterval * spawnRateMultiplier, 0.5f, 2.5f);
        currentSpeed = Mathf.Clamp(baseGlideSpeed * speedMultiplier, 2.5f, 8.0f);
        bombChance = Mathf.Clamp(bombProbability, 0.0f, 0.4f);
    }
}