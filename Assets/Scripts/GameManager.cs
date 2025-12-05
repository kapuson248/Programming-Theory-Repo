using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool gameIsActive = true;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI restartText;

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
        if (Input.GetKeyDown(KeyCode.Space) && !gameIsActive)
        {
            RestartGame();
        }
    }

    private void StartGame()
    {
        gameIsActive = true;
    }
    public void EndGame()
    {
        gameIsActive = false;
        GameOverUI(true);
    }
    private void RestartGame()
    {
        SceneManager.LoadScene(0);
    }
    private void GameOverUI(bool state)
    {
        gameOverText.gameObject.SetActive(state);
        restartText.gameObject.SetActive(state);
    }
}