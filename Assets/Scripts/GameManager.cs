using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CoinCatcher
{
    /// <summary>
    /// Coordinates game state, score, remaining lives, and game-over UI.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Gameplay")]
        [SerializeField] private int startingLives = 3;

        [Header("UI References")]
        [SerializeField] private Text scoreText;
        [SerializeField] private Text livesText;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text finalScoreText;

        private int score;
        private int lives;

        public bool IsGameOver { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            score = 0;
            lives = Mathf.Max(1, startingLives);
            IsGameOver = false;
        }

        private void Start()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }

            RefreshUI();
        }

        private void Update()
        {
            if (IsGameOver && Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
        }

        /// <summary>
        /// Increases the player's score when a coin is caught.
        /// </summary>
        public void AddScore(int amount = 1)
        {
            if (IsGameOver)
            {
                return;
            }

            score += amount;
            RefreshUI();
        }

        /// <summary>
        /// Decrements remaining lives when a coin is missed and triggers game over at zero.
        /// </summary>
        public void LoseLife()
        {
            if (IsGameOver)
            {
                return;
            }

            lives = Mathf.Max(0, lives - 1);
            RefreshUI();

            if (lives <= 0)
            {
                TriggerGameOver();
            }
        }

        /// <summary>
        /// Reloads the active scene to start a fresh run.
        /// </summary>
        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void TriggerGameOver()
        {
            IsGameOver = true;

            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            if (finalScoreText != null)
            {
                finalScoreText.text = $"Final Score: {score}";
            }
        }

        private void RefreshUI()
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score}";
            }

            if (livesText != null)
            {
                livesText.text = $"Lives: {lives}";
            }
        }
    }
}
