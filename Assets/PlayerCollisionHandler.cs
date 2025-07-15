// Attach this to the player (Airplane GameObject)
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerCollisionHandler : MonoBehaviour
{
    public int maxLives = 3;
    public int currentLives;

    public int berriesCollected = 0;
    public int mushroomsCollected = 0;

    public int berriesGoal = 5;
    public int mushroomsGoal = 2;
    public int wrongCollectiblesCollected = 0;
    public int maxWrongCollectibles = 3;

    [Header("UI")]
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI berriesText;
    public TextMeshProUGUI mushroomsText;
    public GameObject brokenHeartImage; // <-- Drag your broken heart UI Image here

    [Header("Game Objects")]
    public GameObject gameOverUI;
    public GameObject germanHameOverUI;
    public GameObject winnerUI;
    public GameObject germanWinnerUI;
    public GameObject gameUI;

    [Header("Audio")]
    public AudioSource obstacleHitSound;
    public AudioSource collectibleSound;
    public AudioSource gameWinSound;
    public AudioSource gameOverSound;

    [Header("Pause/Play Buttons")]
    public GameObject pauseButton; // <- Assign in Inspector
    public GameObject playButton;  // <- Assign in Inspector

    private void Start()
    {
        currentLives = maxLives;
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        string tag = other.tag;

        if (tag == "Obstacle")
        {
            HandleObstacleHit(other.gameObject);
        }
        else if (tag == "Berry" || tag == "Mushroom" || tag == "Collectible")
        {
            HandleCollectible(tag, other.gameObject);
        }
    }

    void HandleObstacleHit(GameObject obstacle)
    {
        obstacleHitSound.Play();
        ShowBrokenHeart();
        LoseLife();
        PoolManager.Instance.ReturnToPool(obstacle);
    }

    void HandleCollectible(string tag, GameObject collectible)
    {
        if (tag == "Berry")
        {
            berriesCollected++;
            collectibleSound.Play();
            berriesText.text = "     " + berriesCollected + "/" + berriesGoal;
        }
        else if (tag == "Mushroom")
        {
            mushroomsCollected++;
            collectibleSound.Play();
            mushroomsText.text = "     " + mushroomsCollected + "/" + mushroomsGoal;
        }
        else if(tag == "Collectible")
        {
            collectibleSound.Play();
            ShowBrokenHeart();
            wrongCollectiblesCollected++;
            LoseLife();
        }

        // Win condition
        if (berriesCollected >= berriesGoal && mushroomsCollected >= mushroomsGoal)
        {
            WinGame();
        }

        PoolManager.Instance.ReturnToPool(collectible);
    }

    void LoseLife()
    {
        currentLives--;
        UpdateUI();

        if (currentLives <= 0 || wrongCollectiblesCollected >= maxWrongCollectibles)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        livesText.text = "      " + currentLives;
        berriesText.text = "     " + berriesCollected + "/" + berriesGoal;
        mushroomsText.text = "     " + mushroomsCollected + "/" + mushroomsGoal;
    }

    void GameOver()
    {
        Time.timeScale = 0;
        gameUI.SetActive(false);
        if (LanguageManager.Instance.currentLanguage == Language.German)
        {
            germanHameOverUI.SetActive(true);
        }
        else
        {
            gameOverUI.SetActive(true);
        }
        gameOverSound.Play();
    }

    void WinGame()
    {
        Time.timeScale = 0;
        gameUI.SetActive(false);
        if (LanguageManager.Instance.currentLanguage == Language.German)
        {
            germanWinnerUI.SetActive(true);
        }
        else
        {
            winnerUI.SetActive(true);
        }
        gameWinSound.Play();
    }

    public void ReplayGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0); // Replace with your main menu scene name
    }

    void ShowBrokenHeart()
    {
        if (brokenHeartImage != null)
        {
            StartCoroutine(ShowBrokenHeartRoutine());
        }
    }

    IEnumerator ShowBrokenHeartRoutine()
    {
        brokenHeartImage.SetActive(true);
        yield return new WaitForSecondsRealtime(1f); // Use WaitForSecondsRealtime because time is paused on GameOver
        brokenHeartImage.SetActive(false);
    }

    // NEW: Pause game when pause button clicked
    public void PauseGame()
    {
        Time.timeScale = 0;
        pauseButton.SetActive(false);
        playButton.SetActive(true);
    }

    // NEW: Resume game when play button clicked
    public void ResumeGame()
    {
        Time.timeScale = 1;
        pauseButton.SetActive(true);
        playButton.SetActive(false);
    }
}
