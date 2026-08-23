using UnityEngine;
using System.Collections;

public class TargetSpawner : MonoBehaviour
{
    [Header("Target Prefab")]
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private float spawnInterval = 1.2f;

    [Header("Pop-Up Grid Parameters")]
    [SerializeField] private Vector2 xRange = new Vector2(-6f, 6f);
    [SerializeField] private Vector2 yRange = new Vector2(-3f, 3.5f);
    [SerializeField] private float popupDuration = 2.5f;

    [Header("Glide Movement Speed")]
    [SerializeField] private float glideSpeed = 4.0f;

    private void Start()
    {
        StartCoroutine(SpawnerRoutine());
    }

    private IEnumerator SpawnerRoutine()
    {
        yield return new WaitForSeconds(1.0f);

        while (true)
        {
            SpawnNewTarget();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnNewTarget()
    {
        if (targetPrefab == null) return;

        // 50% chance for Pop-Up Target, 50% for Horizontal Glider
        bool isGlider = Random.value > 0.5f;

        if (isGlider)
        {
            SpawnGlidingTarget();
        }
        else
        {
            SpawnPopupTarget();
        }
    }

    private void SpawnPopupTarget()
    {
        float posX = Random.Range(xRange.x, xRange.y);
        float posY = Random.Range(yRange.x, yRange.y);

        GameObject target = Instantiate(targetPrefab, new Vector3(posX, posY, 0f), Quaternion.identity);
        Destroy(target, popupDuration);
    }

    private void SpawnGlidingTarget()
    {
        bool fromLeft = Random.value > 0.5f;
        float startX = fromLeft ? xRange.x - 2f : xRange.y + 2f;
        float targetY = Random.Range(yRange.x, yRange.y);
        float direction = fromLeft ? 1f : -1f;

        GameObject target = Instantiate(targetPrefab, new Vector3(startX, targetY, 0f), Quaternion.identity);
        StartCoroutine(GlideRoutine(target, direction));
    }

    private IEnumerator GlideRoutine(GameObject target, float direction)
    {
        float aliveTime = 0f;
        while (target != null && aliveTime < 5.0f)
        {
            target.transform.position += Vector3.right * direction * glideSpeed * Time.deltaTime;
            aliveTime += Time.deltaTime;
            yield return null;
        }

        if (target != null)
        {
            Destroy(target);
        }
    }
}