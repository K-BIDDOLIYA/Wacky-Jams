using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class Speedmode : MonoBehaviour
{
    [Header("Moles")]
    public Jam[] moles;

    [Header("Game Settings")]
    public float minSpawnDelay = 1f;
    public float maxSpawnDelay = 3f;
    public float moleStayTime = 3f;

    [Header("Countdown")]
    public TMP_Text countdownText;

    private bool gameStarted = false;

    void Start()
    {
        foreach (Jam mole in moles)
        {
            mole.SetDown();
        }

        StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        for (int i = 3; i > 0; i--)
        {
            countdownText.text = i.ToString();

            yield return new WaitForSeconds(1f);
        }

        countdownText.text = "GO!";

        yield return new WaitForSeconds(0.5f);

        countdownText.gameObject.SetActive(false);

        Game();
    }

    public void Game()
    {
        if (gameStarted)
            return;

        gameStarted = true;

        StartCoroutine(SpawnMoles());
    }

    IEnumerator SpawnMoles()
    {
        while (gameStarted)
        {
            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);

            yield return new WaitForSeconds(delay);

            List<Jam> availableMoles = new List<Jam>();

            foreach (Jam mole in moles)
            {
                if (mole.IsDown)
                {
                    availableMoles.Add(mole);
                }
            }

            if (availableMoles.Count == 0)
            {
                continue;
            }

            int randomIndex = Random.Range(0, availableMoles.Count);

            Jam selectedMole = availableMoles[randomIndex];

            selectedMole.PopUp();

            yield return new WaitUntil(() => selectedMole.IsReady || selectedMole.IsDown);

            if (selectedMole.IsDown)
                continue;

            float timer = 0f;

            while (timer < moleStayTime && !selectedMole.IsDown)
            {
                timer += Time.deltaTime;
                yield return null;
            }

            if (!selectedMole.IsDown)
            {
                selectedMole.PopDown();
            }
        }
    }
}

