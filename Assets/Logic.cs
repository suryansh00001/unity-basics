using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Logic : MonoBehaviour
{
    public int playerScore = 0;
    public Text scoreText;
    public GameObject gameOverPanel;
    public bool isBirdAlive = true;

    void Start()
    {
        // Ensure bird is alive at start
        isBirdAlive = true;
        
        // Hide the game over panel at the start
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
            Debug.Log("Game Over panel hidden at start.");
        }
        else
        {
            Debug.LogWarning("Game Over Panel is not assigned in the Inspector!");
        }

        if (scoreText == null)
        {
            Debug.LogWarning("Score Text is not assigned in the Inspector! Attempting to find it...");
            scoreText = GameObject.Find("Score")?.GetComponent<Text>();
            
            if (scoreText == null)
            {
                Debug.LogError("Could not find Score Text! Please assign it in the Inspector or ensure there's a GameObject named 'Score' with a Text component.");
            }
            else
            {
                Debug.Log("Score Text found automatically!");
                scoreText.text = "Score: " + playerScore.ToString();
            }
        }
        
        // Ensure game is running at normal speed
        Time.timeScale = 1f;
    }

    [ContextMenu("Increase Score")]
    public void addScore()
    {
        if (!isBirdAlive)
        {
            return;
        }
        
        playerScore += 1;
        if (scoreText != null)
        {
            scoreText.text = "Score: " + playerScore.ToString();
            Debug.Log("Score updated to: " + playerScore);
        }
        else
        {
            Debug.LogError("Cannot update score text - scoreText is null!");
        }
    }

    public void restart()
    {
        isBirdAlive = true;
        Time.timeScale = 1f; // Resume normal time before restarting
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        if (!isBirdAlive)
        {
            return; // Prevent multiple game over calls
        }
        
        isBirdAlive = false;
        Time.timeScale = 0f; // Pause the game
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("Game Over panel activated.");
        }
        else
        {
            Debug.LogError("Game Over Panel is not assigned in the Inspector!");
        }
    }
}
