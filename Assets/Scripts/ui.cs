using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class UI : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text missedText;
    public TMP_Text finalScoreText;

    public GameObject losePanel;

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
        Audio.Instance?.PlayHit();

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
        Audio.Instance?.PlayButton();
        SceneManager.LoadScene(homeScene);
    }

    public void LoadSpeedmode()
    {
        Audio.Instance?.PlayButton();
        SceneManager.LoadScene(speedmodeScene);
    }

    public void LoadGamblemode()
    {
        Audio.Instance?.PlayButton();
        SceneManager.LoadScene(gamblemodeScene);
    }

    public void RestartSpeedmode()
    {
        Audio.Instance?.PlayButton();
        SceneManager.LoadScene(speedmodeScene);
    }

    public void QuitGame()
    {
        Audio.Instance?.PlayButton();
        StartCoroutine(QuitAfterSound());
    }

    IEnumerator QuitAfterSound()
    {
        yield return new WaitForSeconds(0.2f);
        Application.Quit();
    }
}


