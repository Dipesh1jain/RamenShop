using UnityEngine;
using System.Collections.Generic;

public class PlayerProfiler : MonoBehaviour
{
    [Header("ACL Feature Monitoring Status")]
    public Vector2 minReachBounds = new Vector2(0f, 0f);
    public Vector2 maxReachBounds = new Vector2(0f, 0f);
    public float runningAverageVelocity = 0.0f;
    public float fatigueIndex = 0.0f;
    public float lateralHandBias = 0.5f;

    private List<float> rightHandSpeedWindow = new List<float>();
    private List<float> leftHandSpeedWindow = new List<float>();
    private int maxWindowSize = 60;
    private float baselinePeakVelocity = 0.0f;
    private float exponentialMovingAlpha = 0.05f;

    public void UpdatePlayerTelemetryProfile(int handId, Vector3 spatialPos, float velX, float velY)
    {
        float currentSpeedMag = Mathf.Sqrt(velX * velX + velY * velY);

        minReachBounds.x = Mathf.Min(minReachBounds.x, spatialPos.x);
        minReachBounds.y = Mathf.Min(minReachBounds.y, spatialPos.y);
        maxReachBounds.x = Mathf.Max(maxReachBounds.x, spatialPos.x);
        maxReachBounds.y = Mathf.Max(maxReachBounds.y, spatialPos.y);

        List<float> targetHandWindow = (handId == 0) ? rightHandSpeedWindow : leftHandSpeedWindow;
        targetHandWindow.Add(currentSpeedMag);

        if (targetHandWindow.Count > maxWindowSize)
            targetHandWindow.RemoveAt(0);

        float avgSpeed = 0f;
        foreach (float val in targetHandWindow) avgSpeed += val;
        avgSpeed = targetHandWindow.Count > 0 ? avgSpeed / targetHandWindow.Count : 0f;

        if (handId == 0)
        {
            if (currentSpeedMag > baselinePeakVelocity)
                baselinePeakVelocity = currentSpeedMag;

            runningAverageVelocity = (exponentialMovingAlpha * avgSpeed) + ((1.0f - exponentialMovingAlpha) * runningAverageVelocity);

            if (baselinePeakVelocity > 0.5f)
            {
                float calculatedFatigue = 1.0f - (runningAverageVelocity / baselinePeakVelocity);
                fatigueIndex = Mathf.Clamp(calculatedFatigue, 0.0f, 1.0f);
            }
        }

        CalculateLateralHandBias();
    }

    private void CalculateLateralHandBias()
    {
        float rightAvg = GetWindowAverage(rightHandSpeedWindow);
        float leftAvg = GetWindowAverage(leftHandSpeedWindow);

        if ((rightAvg + leftAvg) > 0f)
            lateralHandBias = rightAvg / (rightAvg + leftAvg);
    }

    private float GetWindowAverage(List<float> win)
    {
        float sum = 0f;
        foreach (float f in win) sum += f;
        return win.Count > 0 ? sum / win.Count : 0f;
    }
}