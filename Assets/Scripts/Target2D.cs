using UnityEngine;
using System.Collections;

public class Target2D : MonoBehaviour
{
    [SerializeField] private bool isBomb = false;
    [SerializeField] private int bulletReward = 1;
    [SerializeField] private int scoreReward = 100;
    [SerializeField] private int bombPenalty = 3;

    private bool isHit = false;
    private float spawnTime;

    private void Start()
    {
        spawnTime = Time.time;
    }

    public void OnHit()
    {
        if (isHit) return;
        isHit = true;

        float reactionTime = Time.time - spawnTime;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        // Notify Game Manager & AI Profiler
        if (isBomb)
        {
            if (GameManager.Instance != null) GameManager.Instance.OnBombHit(bombPenalty);
            Debug.Log("<color=#ef4444>[BOMB HIT]</color> Lost 3 bullets!");
        }
        else
        {
            if (GameManager.Instance != null) GameManager.Instance.OnTargetHit(bulletReward, scoreReward);
        }

        PlayerProfiler profiler = FindFirstObjectByType<PlayerProfiler>();
        if (profiler != null) profiler.RecordShot(!isBomb, reactionTime);

        StartCoroutine(HitVisualEffect());
    }

    private IEnumerator HitVisualEffect()
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = isBomb ? Color.black : Color.green;
        }

        transform.localScale *= 1.3f;
        yield return new WaitForSeconds(0.08f);
        Destroy(gameObject);
    }
}