using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    private static int score;
    private static int checkpointScore;

    private void Start()
    {
        UpdateScoreText();
    }

    public void AddPoints(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    public static void SaveCheckpointScore()
    {
        checkpointScore = score;
    }

    public static void RestoreCheckpointScore()
    {
        score = checkpointScore;
    }

    public static void ResetRunScore()
    {
        score = 0;
        checkpointScore = 0;
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = $"x{score}";
    }
}