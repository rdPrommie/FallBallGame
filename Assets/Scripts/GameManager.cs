using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private PlatformSpawner platformSpawner;

    [Header("UI")]
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Score")]
    [SerializeField] private float scoreMultiplier = 1f;

    private float startY;
    private float bestDistance;

    public bool IsPlaying { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        StartGame();
    }

    private void Update()
    {
        if (!IsPlaying)
        {
            return;
        }

        UpdateScore();
    }

    public void StartGame()
    {
        IsPlaying = true;
        gameOverPanel.SetActive(false);

        startY = player.transform.position.y;
        bestDistance = 0f;
        UpdateScoreText(0);

        platformSpawner.ResetPlatforms(player.transform.position.y);
    }

    private void UpdateScore()
    {
        float fallenDistance = Mathf.Max(0f, (startY - player.transform.position.y) * scoreMultiplier);

        if (fallenDistance > bestDistance)
        {
            bestDistance = fallenDistance;
            UpdateScoreText(Mathf.FloorToInt(bestDistance));
        }
    }

    private void UpdateScoreText(int value)
    {
        scoreText.text = "Score: " + value;
    }

    public void TriggerGameOver()
    {
        IsPlaying = false;
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
