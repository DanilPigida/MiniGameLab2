using TMPro;
using UnityEngine;

public class KillZone : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;

    private void Start()
    {
        UpdateScoreText();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Orange"))
        {
            score += 50;           // додаємо очки
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Blue"))
        {
            score -= 50;           // віднімаємо очки
            Destroy(other.gameObject);
        }

        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
}