using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public TextMeshProUGUI highScoreText; // Добавь UI-элемент для отображения рекорда

    void Start()
    {
        // Отображаем рекорд
        float highScore = PlayerPrefs.GetFloat("HighScore", 0f);
        if (highScoreText != null)
        {
            highScoreText.text = "HIGH SCORE: " + Mathf.FloorToInt(highScore).ToString();
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(2); // SampleScene
    }

    public void ExitGame()
    {
        Debug.Log("Game Quit!");
        Application.Quit();
    }
}