using UnityEngine;
using UnityEngine.SceneManagement;

public class Audio : MonoBehaviour
{
    public static Audio Instance;
    
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Clips")]
    public AudioClip bgm;
    public AudioClip firstMistake;
    public AudioClip secondMistake;
    public AudioClip gameOver;
    public AudioClip buttonClick;
    public AudioClip hit;

    private float originalVolume;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        originalVolume = bgmSource.volume;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        if (SceneManager.GetActiveScene().name == "Home" ||
            SceneManager.GetActiveScene().name == "Speedmode")
        {
            StartBGM();
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Home" || scene.name == "Speedmode")
        {
            StartBGM();
        }
    }

    public void StartBGM()
    {
        bgmSource.volume = originalVolume;
        bgmSource.clip = bgm;
        bgmSource.loop = true;

        if (!bgmSource.isPlaying)
            bgmSource.Play();
    }

    public void FirstMistake()
    {
        bgmSource.volume *= 0.67f;
        sfxSource.PlayOneShot(firstMistake);
    }

    public void SecondMistake()
    {
        bgmSource.volume *= 0.67f;
        sfxSource.PlayOneShot(secondMistake);
    }

    public void GameOver()
    {
        bgmSource.Stop();
        sfxSource.PlayOneShot(gameOver);
    }

    public void PlayButton()
    {
        sfxSource.PlayOneShot(buttonClick);
    }

    public void PlayHit()
    {
        sfxSource.PlayOneShot(hit);
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}

