using UnityEngine;

public class PlayerProfiler : MonoBehaviour
{
    [Header("Telemetry Metrics")]
    public int totalShots = 0;
    public int totalHits = 0;
    public float currentAccuracy = 0f;
    public float rollingReactionTime = 0f;
    public int consecutiveHits = 0;

    [Header("AI Evaluation Settings")]
    [SerializeField] private TargetSpawner spawner;
    [SerializeField] private float evaluationWindow = 4.0f;
    private float evalTimer = 0f;

    public void RecordShot(bool hit, float targetLifetime = 0f)
    {
        totalShots++;
        if (hit)
        {
            totalHits++;
            consecutiveHits++;
            rollingReactionTime = rollingReactionTime == 0f ? targetLifetime : Mathf.Lerp(rollingReactionTime, targetLifetime, 0.25f);
        }
        else
        {
            consecutiveHits = 0;
        }

        currentAccuracy = totalShots > 0 ? (float)totalHits / totalShots : 0f;
    }

    private void Update()
    {
        evalTimer += Time.deltaTime;
        if (evalTimer >= evaluationWindow)
        {
            RunLocalAIInference();
            evalTimer = 0f;
        }
    }

    private void RunLocalAIInference()
    {
        if (totalShots < 3 || spawner == null) return;

        // Player Flow State Assessment
        // Case 1: High skill / Flow state -> Increase challenge
        if (currentAccuracy >= 0.70f || consecutiveHits >= 4)
        {
            spawner.ApplyDifficultyVector(
                spawnRateMultiplier: 0.8f,   // Faster spawns
                speedMultiplier: 1.25f,      // Faster glides
                bombProbability: 0.25f       // Introduce bombs
            );
            GameManager.Instance.SetDrainInterval(1.8f);
            Debug.Log("<color=#38bdf8>[AI AGENT]</color> State: MASTER. Difficulty scaled up.");
        }
        // Case 2: Player Struggling -> Ease challenge
        else if (currentAccuracy < 0.40f)
        {
            spawner.ApplyDifficultyVector(
                spawnRateMultiplier: 1.3f,   // Slower spawns
                speedMultiplier: 0.8f,       // Slower glides
                bombProbability: 0.05f       // Fewer bombs
            );
            GameManager.Instance.SetDrainInterval(2.5f);
            Debug.Log("<color=#fb923c>[AI AGENT]</color> State: STRUGGLING. Difficulty scaled down.");
        }
    }
}