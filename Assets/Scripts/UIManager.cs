using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public Slider healthBar;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public Image fillImage;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (scoreText != null)
            scoreText.text = "Score: 0";

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);
    }

    public void UpdateHealth(int current, int max)
    {
        if (healthBar != null)
        {
            healthBar.maxValue = max;
            healthBar.value = current;
        }

        if (fillImage != null)
        {
            float healthPercent = (float)current / max;
            fillImage.color = Color.Lerp(Color.red, Color.green, healthPercent);
        }
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    public void ShowGameOver()
    {
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "GAME OVER\nPress R to Restart";
        }
    }
}