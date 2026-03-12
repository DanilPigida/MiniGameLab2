using UnityEngine;
using TMPro; // Додайте using для TextMeshPro

/// <summary>
/// Manages score counting and display.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    [Header("Score Settings")]
    [SerializeField] private int orangeScoreValue = 10; // Очки за оранжевий об'єкт
    [SerializeField] private int blueScoreValue = -5;   // Очки за синій об'єкт (від'ємні)
    [SerializeField] private int minScore = -100;       // Мінімальний ліміт очок
    [SerializeField] private int maxScore = 1000;       // Максимальний ліміт очок

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText; // Текст для відображення очок
    [SerializeField] private TextMeshProUGUI highScoreText; // Текст для рекорду
    [SerializeField] private Color positiveColor = Color.green;
    [SerializeField] private Color negativeColor = Color.red;

    [Header("Effects")]
    [SerializeField] private bool showFloatingText = true;
    [SerializeField] private GameObject floatingTextPrefab; // Prefab з TextMeshPro для спливаючого тексту
    [SerializeField] private float floatingTextDuration = 1f;

    // Private variables
    private int currentScore = 0;
    private int highScore = 0;

    // Public properties
    public int CurrentScore => currentScore;
    public int HighScore => highScore;

    private void Start()
    {
        // Завантажуємо рекорд
        LoadHighScore();

        // Оновлюємо відображення
        UpdateScoreDisplay();
    }

    /// <summary>
    /// Додає очки за спійманий об'єкт
    /// </summary>
    public void AddScore(string objectTag, Vector3 worldPosition)
    {
        int pointsToAdd = 0;
        string objectType = "";

        // Визначаємо кількість очок за тегом
        switch (objectTag)
        {
            case "Orange": // Тег для оранжевого об'єкта
                pointsToAdd = orangeScoreValue;
                objectType = "ORANGE";
                break;
            case "Blue": // Тег для синього об'єкта
                pointsToAdd = blueScoreValue;
                objectType = "BLUE";
                break;
            default:
                Debug.LogWarning($"Unknown object tag: {objectTag}");
                return;
        }

        // Змінюємо рахунок
        currentScore += pointsToAdd;

        // Обмежуємо рахунок
        currentScore = Mathf.Clamp(currentScore, minScore, maxScore);

        // Перевіряємо рекорд
        if (currentScore > highScore)
        {
            highScore = currentScore;
            SaveHighScore();
        }

        // Оновлюємо відображення
        UpdateScoreDisplay();

        // Показуємо спливаючий текст
        if (showFloatingText && floatingTextPrefab != null)
        {
            ShowFloatingText(pointsToAdd, objectType, worldPosition);
        }

        // Логування
        Debug.Log($"Score changed by {pointsToAdd}. Current score: {currentScore}");
    }

    /// <summary>
    /// Скидає рахунок
    /// </summary>
    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreDisplay();
        Debug.Log("Score reset to 0");
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore}";

            // Змінюємо колір в залежності від значення
            if (currentScore >= 0)
            {
                scoreText.color = positiveColor;
            }
            else
            {
                scoreText.color = negativeColor;
            }
        }

        if (highScoreText != null)
        {
            highScoreText.text = $"Best: {highScore}";
        }
    }

    private void ShowFloatingText(int points, string objectType, Vector3 position)
    {
        // Створюємо текст в позиції об'єкта
        GameObject floatingObj = Instantiate(floatingTextPrefab, position, Quaternion.identity);
        TextMeshProUGUI floatingText = floatingObj.GetComponent<TextMeshProUGUI>();

        if (floatingText != null)
        {
            string sign = points > 0 ? "+" : "";
            floatingText.text = $"{sign}{points} ({objectType})";
            floatingText.color = points > 0 ? positiveColor : negativeColor;
        }

        // Знищуємо через певний час
        Destroy(floatingObj, floatingTextDuration);
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Перевіряє чи досягнуто максимальний рахунок
    /// </summary>
    public bool IsMaxScoreReached()
    {
        return currentScore >= maxScore;
    }

    /// <summary>
    /// Перевіряє чи досягнуто мінімальний рахунок
    /// </summary>
    public bool IsMinScoreReached()
    {
        return currentScore <= minScore;
    }
}