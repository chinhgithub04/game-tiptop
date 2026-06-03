using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public static bool IsGameOver;
    public static bool IsGamePaused;

    public GameObject PlayingUI;
    public GameObject PauseMenuUI;
    public GameObject GameOverUI;
    public Text PlayingScoreText;
    public Text GameOverScoreText;
    public Text GameOverBestScoreText;

    private int score;
    private int bestScore;
    private AudioSource audioSource;
    private AudioClip gameOverClip;
    private AudioClip highScoreClip;
    private bool hasPlayedHighScoreSoundThisSession = false;

    public int Score
    {
        get { return score; }
        set
        {
            if (value >= 0)
            {
                score = value;
            }
            else
            {
                score = 0;
            }
            PlayingScoreText.text = "Score: " + score;

            // Check for new high score during this run
            if (score > bestScore)
            {
                if (!hasPlayedHighScoreSoundThisSession)
                {
                    hasPlayedHighScoreSoundThisSession = true;
                    PlaySoundEffect(highScoreClip);
                }
            }
        }
    }

    public int BestScore
    {
        get { return bestScore; }
        set
        {
            if (value >= 0)
            {
                bestScore = value;
            }
            else
            {
                bestScore = 0;
            }
            GameOverBestScoreText.text = "Best Score: " + bestScore;
        }
    }

    void Awake()
    {
        IsGameOver = false;
        IsGamePaused = false;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.loop = false;

        gameOverClip = Resources.Load<AudioClip>("gameover");
        highScoreClip = Resources.Load<AudioClip>("highscore");
        hasPlayedHighScoreSoundThisSession = false;

        Score = 0;
        BestScore = PlayerPrefs.GetInt(MainController.Prefs_BestScore_Key, MainController.Prefs_BestScore_DefaultValue);
        PlayingUI.SetActive(true);
        GameOverUI.SetActive(false);
        PauseMenuUI.SetActive(false);
    }

    void Start()
    {
        Time.timeScale = 1;
        TapsellStandardBanner.Hide();
        InvokeRepeating("addScore", 1f, 1f);
    }

    void Update()
    {
        if (!IsGameOver && Input.GetKeyDown(KeyCode.Escape))
        {
            PauseMenuToggle();
        }
    }

    private void addScore()
    {
        Score++;
    }

    public void AddBonusScore(int amount)
    {
        if (!IsGameOver && !IsGamePaused)
        {
            Score += amount;
        }
    }

    public void GameOver()
    {
        IsGameOver = true;
        Time.timeScale = 0;
        TapsellStandardBanner.Show();
        CancelInvoke("addScore");
        if (Score > BestScore)
        {
            BestScore = Score;
            PlayerPrefs.SetInt(MainController.Prefs_BestScore_Key, BestScore);
        }
        ColorEffect.ColorIndex++;
        PlayerPrefs.SetInt(MainController.Prefs_ColorIndex_Key, ColorEffect.ColorIndex);
        ColorEffect.ColorIndex--;
        PlayingUI.SetActive(false);
        GameOverScoreText.text = "SCORE\n" + score;
        GameOverBestScoreText.text = "BEST SCORE\n" + bestScore;
        GameOverUI.SetActive(true);
        PlayerPrefs.Save();

        // Play Game Over sound effect
        PlaySoundEffect(gameOverClip);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(1);
        IsGameOver = false;
        IsGamePaused = false;
    }

    public void PauseMenuToggle()
    {
        if (!PauseMenuUI.activeSelf)
        {
            IsGamePaused = true;
            Time.timeScale = 0;
            PauseMenuUI.SetActive(true);
        }
        else
        {
            IsGamePaused = false;
            PauseMenuUI.SetActive(false);
            Time.timeScale = 1;
        }
    }

    private void PlaySoundEffect(AudioClip clip)
    {
        if (PlayerPrefs.GetInt(MainController.Prefs_Sounds_Key, MainController.Prefs_Sounds_DefaultValue) == 1)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
