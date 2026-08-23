using UnityEngine;

public class PlayerProfiler : MonoBehaviour
{
    [Header("Telemetry Profiler")]
    public int totalShots = 0;
    public int totalHits = 0;
    public float rollingAccuracy = 0.5f;
    public float avgReactionTime = 0.8f;
    public int consecutiveHits = 0;

    [Header("Reinforcement Learning Bandit Agent")]
    [SerializeField] private TargetSpawner spawner;
    [SerializeField] private float stepInterval = 4.0f;
    [SerializeField] private float epsilon = 0.15f; // Exploration rate
    [SerializeField] private float learningRate = 0.2f;

    // Action Space Discretization: [SpawnIntervalMultiplier, SpeedMultiplier, BombProbability]
    private readonly float[][] actionSpace = new float[][]
    {
        new float[] { 1.3f, 0.85f, 0.05f }, // Action 0: Casual (Easing)
        new float[] { 1.0f, 1.00f, 0.10f }, // Action 1: Balanced (Standard)
        new float[] { 0.8f, 1.20f, 0.20f }, // Action 2: Intense (Hard)
        new float[] { 0.65f, 1.40f, 0.30f } // Action 3: Expert (Max Flow Challenge)
    };

    private float[] qValues = new float[4];
    private int lastSelectedAction = 1;
    private float stepTimer = 0f;
    private int windowShots = 0;
    private int windowHits = 0;

    public void RecordShot(bool hit, float reactionDuration = 0f)
    {
        totalShots++;
        windowShots++;

        if (hit)
        {
            totalHits++;
            windowHits++;
            consecutiveHits++;
            if (reactionDuration > 0f)
                avgReactionTime = Mathf.Lerp(avgReactionTime, reactionDuration, 0.2f);
        }
        else
        {
            consecutiveHits = 0;
        }

        rollingAccuracy = (float)totalHits / totalShots;
    }

    private void Update()
    {
        stepTimer += Time.deltaTime;
        if (stepTimer >= stepInterval)
        {
            RunBanditLearningStep();
            stepTimer = 0f;
        }
    }

    private void RunBanditLearningStep()
    {
        if (spawner == null || windowShots == 0) return;

        // 1. Calculate Policy Reward
        // Optimal engagement occurs when player accuracy is ~65% (Flow State Zone)
        float windowAccuracy = (float)windowHits / windowShots;
        float accuracyError = Mathf.Abs(windowAccuracy - 0.65f);

        // Gaussian Flow Reward Formulation
        float reward = Mathf.Exp(-Mathf.Pow(accuracyError / 0.25f, 2.0f)) + (consecutiveHits * 0.05f);

        // 2. Q-Learning Value Update
        qValues[lastSelectedAction] += learningRate * (reward - qValues[lastSelectedAction]);
        Debug.Log($"<color=#38bdf8>[RL AGENT]</color> Action {lastSelectedAction} | Reward: {reward:F2} | Q-Val: {qValues[lastSelectedAction]:F2}");

        // 3. Epsilon-Greedy Action Selection Policy
        if (Random.value < epsilon)
        {
            // Explore
            lastSelectedAction = Random.Range(0, actionSpace.Length);
        }
        else
        {
            // Exploit: Select action with maximum expected Q-value
            int bestAction = 0;
            float maxQ = qValues[0];
            for (int i = 1; i < qValues.Length; i++)
            {
                if (qValues[i] > maxQ)
                {
                    maxQ = qValues[i];
                    bestAction = i;
                }
            }
            lastSelectedAction = bestAction;
        }

        // 4. Apply Action Vector to Environment
        float[] selectedPolicy = actionSpace[lastSelectedAction];
        spawner.ApplyDifficultyVector(selectedPolicy[0], selectedPolicy[1], selectedPolicy[2]);

        // Reset window counters
        windowShots = 0;
        windowHits = 0;
    }
}