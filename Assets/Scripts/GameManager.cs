using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // ENCAPSULATION
    public static GameManager Instance { get; private set; }

    public bool gameIsActive = true;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI restartText;
    public TextMeshProUGUI timerText;

    private float timer = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        GameOverUI(false);
    }

    private void Start()
    {
        StartGame();
    }

    private void Update()
    {
        if (gameIsActive)
        {
            timer += Time.deltaTime;
            UpdateTimerDisplay();
        }

        if (Input.GetKeyDown(KeyCode.Space) && !gameIsActive)
        {
            RestartGame();
        }
    }

    private void StartGame()
    {
        timer = 0f;
        gameIsActive = true;
    }
    public void EndGame()
    {
        // ABSTRACTION
        UpdateTimerDisplay();
        gameIsActive = false;
        GameOverUI(true);
    }
    private void RestartGame()
    {
        SceneManager.LoadScene(0);
    }
    // ABSTRACTION
    private void GameOverUI(bool state)
    {
        gameOverText.gameObject.SetActive(state);
        restartText.gameObject.SetActive(state);
    }
    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);


        string timeString = string.Format("Timer: " + "{0:00}:{1:00}", minutes, seconds);

        if (timerText != null)
        {
            timerText.text = timeString;
        }
    }
}