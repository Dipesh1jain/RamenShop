using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static GameManager Instance { get; private set; }

    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI bulletText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Economy Settings")]
    [SerializeField] private int maxBullets = 15;
    [SerializeField] private int startingBullets = 10;
    [SerializeField] private float bulletDrainInterval = 2.0f;

    [Header("Current Stats")]
    public int currentBullets;
    public int currentScore;
    public bool isGameOver = false;

    private float drainTimer = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    void Start()
    {
        currentBullets = startingBullets;
        currentScore = 0;
        isGameOver = false;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Update();

    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver) return;
        // Drain 1 bullet eveey X Seconds

        drainTimer += Time.deltaTime;
        if (drainTimer >= bulletDrainInterval) {
            ConsumeBullet(1);
            drainTimer = 0f;
        }
    }

    public void OnTargetHit(int bulletReward = 1 , int scoreReward = 100){
        if (isGameOver) return;

        currentBullets = Mathf.Clamp(currentBullets + bulletReward, 0, maxBullets);
        currentScore += scoreReward;
        UpdateUI();

    }
    public void OnBombHit(int penaltyBullets = 3)
    {
        if (isGameOver) return;

        ConsumeBullet(penaltyBullets);
    }

    public void ConsumeBullet(int amount)
    {
        currentBullets = Mathf.Max(0, currentBullets - amount);
        UpdateUI();

        if (currentBullets <= 0)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        isGameOver = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Debug.Log("<color=#ef4444>[GAME OVER]</color> Ran out of bullets!");
    }

    private void UpdateUI()
    {
        if (bulletText != null) bulletText.text = $"Bullets: {currentBullets}";
        if (scoreText != null) scoreText.text = $"Score: {currentScore}";
    }

    public void SetDrainInterval(float newInterval)
    {
        bulletDrainInterval = Mathf.Clamp(newInterval, 0.8f, 3.5f);
    }
}
