using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class Speedmode : MonoBehaviour
{
    [Header("Jams")]
    public Jam[] moles;
    public int maxSimultaneousMoles = 5;

    [Header("UI")]
    public UI ui;
    public TMPro.TMP_Text countdownText;

    public float minSpawnDelay = 0.9f;
    public float maxSpawnDelay = 1.5f;
    public float moleStayTime = 1.4f;
    public float moleSpeed = 7f;
/////////////////////////
    public float minSpawnDelayLimit = 0.3f;
    public float maxSpawnDelayLimit = 0.6f;
    public float minStayTime = 0.6f;
    public float maxMoleSpeed = 15f;
//////////////////////////////////
    public float spawnReductionPerHit = 0.006f;
    public float stayReductionPerHit = 0.004f;
    public float speedIncreasePerHit = 0.025f;
    public float hitsPerAdditionalMole = 40f;
//////////////////////////
    private bool gameStarted;

    private float startingMinDelay;
    private float startingMaxDelay;
    private float startingStayTime;
    private float startingSpeed;

    public ScaryJam scaryJam;

    

    void Start()///////////////////////////
    {
        startingMinDelay = minSpawnDelay;
        startingMaxDelay = maxSpawnDelay;
        startingStayTime = moleStayTime;
        startingSpeed = moleSpeed;

        if (ui == null)
        {
            Debug.LogError("UI reference is missing!");
            enabled = false;
            return;
        }

        ui.ResetStats();

        foreach (Jam jam in moles)
        {
            if (jam == null)
                continue;

            jam.SetDown();
            jam.moveSpeed = moleSpeed;
            jam.OnMoleHit += RegisterHit;
        }

        StartCoroutine(Countdown());
    }



    IEnumerator Countdown()/////////////////////////////
    {
        for (int i = 3; i > 0; i--)
        {
            if (countdownText != null)
                countdownText.text = i.ToString();

            yield return new WaitForSeconds(1f);
        }

        if (countdownText != null)
        {
            countdownText.text = "GO!";
            yield return new WaitForSeconds(0.5f);
            countdownText.gameObject.SetActive(false);
        }

        Game();
    }



    public void Game()
    {
        if (gameStarted)
            return;

        gameStarted = true;
        StartCoroutine(SpawnJams());
    }



    IEnumerator SpawnJams()/////////////////////////////////////////////
    {
        while (gameStarted)
        {
            yield return new WaitForSeconds(
                UnityEngine.Random.Range(minSpawnDelay, maxSpawnDelay)
            );

            List<Jam> availableJams = new List<Jam>();
            int activeCount = 0;

            foreach (Jam jam in moles)
            {
                if (jam == null)
                    continue;

                if (jam.IsDown)
                    availableJams.Add(jam);
                else
                    activeCount++;
            }

            int moleLimit = Mathf.Min(
                maxSimultaneousMoles,
                1 + Mathf.FloorToInt(
                    ui.HitCount / Mathf.Max(1f, hitsPerAdditionalMole)
                )
            );

            if (availableJams.Count == 0 || activeCount >= moleLimit)
                continue;

            Jam selectedJam = availableJams[
                UnityEngine.Random.Range(0, availableJams.Count)
            ];

            StartCoroutine(HandleJam(selectedJam));
        }
    }



    IEnumerator HandleJam(Jam jam)
    {
        bool wasHit = false;

        Action hitHandler = () => wasHit = true;
        jam.OnMoleHit += hitHandler;

        jam.PopUp();

        yield return new WaitUntil(
            () => jam.IsReady || jam.IsDown || !gameStarted
        );

        if (!gameStarted || jam.IsDown)
        {
            jam.OnMoleHit -= hitHandler;
            yield break;
        }

        float timer = 0f;

        while (timer < moleStayTime && !wasHit && gameStarted)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        jam.OnMoleHit -= hitHandler;

        if (gameStarted && !wasHit)
        {
            bool gameOver = ui.RegisterMiss();

            jam.PopDown();

            //------
            if (ui.MissedCount == 1)
            {
                Audio.Instance?.FirstMistake();
                scaryJam.Appear();
            }

            //-----
            else if (ui.MissedCount == 2)
            {
                Audio.Instance?.SecondMistake();
                scaryJam.PopOut();
            }

            // -----
            else if (gameOver)
            {
                Audio.Instance?.GameOver();
                EndGame();
            }
        }
    }



    void RegisterHit()
    {
        if (!gameStarted)
            return;

        ui.RegisterHit(10);

        minSpawnDelay = Mathf.Max(
            minSpawnDelayLimit,
            startingMinDelay - ui.HitCount * spawnReductionPerHit
        );

        maxSpawnDelay = Mathf.Max(
            maxSpawnDelayLimit,
            startingMaxDelay - ui.HitCount * spawnReductionPerHit
        );

        moleStayTime = Mathf.Max(
            minStayTime,
            startingStayTime - ui.HitCount * stayReductionPerHit
        );

        moleSpeed = Mathf.Min(
            maxMoleSpeed,
            startingSpeed + ui.HitCount * speedIncreasePerHit
        );

        foreach (Jam jam in moles)
        {
            if (jam != null)
                jam.moveSpeed = moleSpeed;
        }

        Audio.Instance?.PlayHit();
    }



    void EndGame()
    {
        if (!gameStarted)
            return;

        gameStarted = false;

        foreach (Jam jam in moles)
        {
            if (jam != null && !jam.IsDown)
                jam.PopDown();
        }

        ui.ShowLosePanel();
    }



    void OnDestroy()
    {
        foreach (Jam jam in moles)
        {
            if (jam != null)
                jam.OnMoleHit -= RegisterHit;
        }
    }
}

