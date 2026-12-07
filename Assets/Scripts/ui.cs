using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UI : MonoBehaviour
{
    [Header("Statistics")]
    public TMP_Text scoreText;
    public TMP_Text missedText;
    public TMP_Text finalScoreText;

    [Header("Panels")]
    public GameObject losePanel;

    [Header("Scene Names")]
    public string homeScene = "Home";
    public string speedmodeScene = "Speedmode";
    public string gamblemodeScene = "Gamblemode";

    public int Score { get; private set; }
    public int HitCount { get; private set; }
    public int MissedCount { get; private set; }

    void Start()
    {
        ResetStats();
    }

    public void ResetStats()
    {
        Score = 0;
        HitCount = 0;
        MissedCount = 0;

        UpdateStats();

        if (losePanel != null)
            losePanel.SetActive(false);
    }

    public void RegisterHit(int points)
    {
        HitCount++;
        Score += points;

        UpdateStats();
    }

    public bool RegisterMiss()
    {
        MissedCount++;

        UpdateStats();

        return MissedCount >= 3;
    }

    void UpdateStats()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + Score;

        if (missedText != null)
            missedText.text = "Missed: " + MissedCount;
    }

    public void ShowLosePanel()
    {
        if (finalScoreText != null)
            finalScoreText.text = "Final Score: " + Score;

        if (losePanel != null)
            losePanel.SetActive(true);
    }
    public void LoadHome()
    {
        SceneManager.LoadScene(homeScene);
    }

    public void LoadSpeedmode()
    {
        SceneManager.LoadScene(speedmodeScene);
    }

    public void LoadGamblemode()
    {
        SceneManager.LoadScene(gamblemodeScene);
    }

    public void RestartSpeedmode()
    {
        SceneManager.LoadScene(speedmodeScene);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

