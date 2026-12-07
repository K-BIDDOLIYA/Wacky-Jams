using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class Speedmode : MonoBehaviour
{
    [Header("Moles")]
    public Jam[] moles;

    [Header("Countdown")]
    public TMP_Text countdownText;

    [Header("Initial Difficulty")]
    public float minSpawnDelay = 2f;
    public float maxSpawnDelay = 3f;
    public float moleStayTime = 3f;
    public float moleSpeed = 5f;

    [Header("Maximum Difficulty")]
    public float minSpawnDelayLimit = 0.45f;
    public float maxSpawnDelayLimit = 0.8f;
    public float minStayTime = 0.9f;
    public float maxMoleSpeed = 12f;
    public int maxSimultaneousMoles = 5;

    [Header("Gradual Difficulty Scaling")]
    [Tooltip("Number of hits required for one full difficulty progression unit.")]
    public float hitsPerProgression = 100f;

    [Tooltip("Spawn delay reduction per hit.")]
    public float spawnReductionPerHit = 0.004f;

    [Tooltip("Stay time reduction per hit.")]
    public float stayReductionPerHit = 0.003f;

    [Tooltip("Movement speed increase per hit.")]
    public float speedIncreasePerHit = 0.01f;

    [Tooltip("Progress required before another simultaneous mole becomes available.")]
    public float hitsPerAdditionalMole = 100f;

    [Header("Statistics")]
    public int HitCount { get; private set; } = 0;

    private bool gameStarted = false;

    private void Start()
    {
        foreach (Jam mole in moles)
        {
            mole.SetDown();
            mole.OnMoleHit += RegisterHit;
            mole.moveSpeed = moleSpeed;
        }

        StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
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

    private IEnumerator SpawnMoles()
    {
        while (gameStarted)
        {
            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);

            yield return new WaitForSeconds(delay);

            List<Jam> availableMoles = new List<Jam>();

            int activeCount = 0;

            foreach (Jam mole in moles)
            {
                if (mole.IsDown)
                    availableMoles.Add(mole);
                else
                    activeCount++;
            }

            if (availableMoles.Count == 0)
                continue;

            // Calculate the gradually increasing active mole limit.
            float additionalMoles =
                HitCount / hitsPerAdditionalMole;

            int currentMoleLimit = Mathf.Min(
                maxSimultaneousMoles,
                1 + Mathf.FloorToInt(additionalMoles)
            );

            if (activeCount >= currentMoleLimit)
                continue;

            int randomIndex = Random.Range(0, availableMoles.Count);

            Jam selectedMole = availableMoles[randomIndex];

            selectedMole.PopUp();

            yield return new WaitUntil(
                () => selectedMole.IsReady || selectedMole.IsDown
            );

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

    private void RegisterHit()
    {
        HitCount++;

        // Continuously scale difficulty based on total successful hits.

        minSpawnDelay = Mathf.Max(
            minSpawnDelayLimit,
            2f - HitCount * spawnReductionPerHit
        );

        maxSpawnDelay = Mathf.Max(
            maxSpawnDelayLimit,
            3f - HitCount * spawnReductionPerHit
        );

        moleStayTime = Mathf.Max(
            minStayTime,
            3f - HitCount * stayReductionPerHit
        );

        moleSpeed = Mathf.Min(
            maxMoleSpeed,
            5f + HitCount * speedIncreasePerHit
        );

        // Update movement speed for all moles.
        foreach (Jam mole in moles)
        {
            mole.moveSpeed = moleSpeed;
        }
    }

    private void OnDestroy()
    {
        foreach (Jam mole in moles)
        {
            if (mole != null)
                mole.OnMoleHit -= RegisterHit;
        }
    }
}

