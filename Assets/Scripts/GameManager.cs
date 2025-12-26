using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject restartButton;
    private float score = 0f;
    private bool isGameOver = false;

    void Start()
    {
        if (restartButton != null) restartButton.SetActive(false);
        Time.timeScale = 1;

        // Загружаем текущий рекорд
        score = 0f;
        if (scoreText != null) scoreText.text = "SCORE: 0";
    }

    void Update()
    {
        if (isGameOver) return;

        score += Time.deltaTime;
        if (scoreText != null) scoreText.text = "SCORE: " + Mathf.FloorToInt(score).ToString();
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;

        // Сохраняем рекорд
        float highScore = PlayerPrefs.GetFloat("HighScore", 0f);
        if (score > highScore)
        {
            PlayerPrefs.SetFloat("HighScore", score);
            PlayerPrefs.Save();
        }

        if (restartButton != null)
        {
            restartButton.SetActive(true);
            Button button = restartButton.GetComponent<Button>();
            if (button != null)
            {
                ColorBlock colors = button.colors;
                colors.normalColor = new Color(0.8f, 0.8f, 0.8f, 1f);
                button.colors = colors;
            }
        }
        else
        {
            Debug.LogError("RestartButton is not assigned!");
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    public bool GetIsGameOver()
    {
        return isGameOver;
    }

    public void AddScore(float points)
    {
        score += points;
        if (scoreText != null) scoreText.text = "SCORE: " + Mathf.FloorToInt(score).ToString();
    }
}