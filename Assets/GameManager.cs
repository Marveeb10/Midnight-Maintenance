using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // UI text references assigned in the Inspector.
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI timerText;

    // The player has 60 seconds to complete the room.
    public float timeRemaining = 60f;

    // Becomes true after all ectoplasm is cleaned.
    public bool DoorUnlocked { get; private set; }

    private int cleaned = 0;
    private int total = 4;
    private bool gameFinished = false;
    private bool warningPlayed = false;

    void Awake()
    {
        // Allow other scripts to communicate with this manager.
        instance = this;
    }

    void Start()
    {
        progressText.text = "Cleaned: 0 / 4";
        timerText.text = "Time: 60";
    }

    void Update()
    {
        // Press R to restart the current room.
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Stop the timer after winning or losing.
        if (gameFinished)
        {
            return;
        }

        // Count down the room timer.
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;

            int seconds = Mathf.CeilToInt(timeRemaining);
            timerText.text = "Time: " + seconds;

            // Play one warning sound during the last 10 seconds.
            if (seconds <= 10 && seconds > 0 && !warningPlayed)
            {
                AudioManager.instance.PlayWarningSound();
                warningPlayed = true;
            }
        }
        else
        {
            timeRemaining = 0;
            timerText.text = "Time: 0";
            progressText.text = "Time's Up! Press R to Restart";
            gameFinished = true;
        }
    }

    public void EctoplasmCleaned()
    {
        if (gameFinished)
        {
            return;
        }

        cleaned++;

        // Unlock the exit after all stains are cleaned.
        if (cleaned >= total)
        {
            DoorUnlocked = true;
            progressText.text = "Exit unlocked! Reach the gold door!";
        }
        else
        {
            progressText.text = "Cleaned: " + cleaned + " / " + total;
        }
    }

    public void GhostCaught()
    {
        if (gameFinished)
        {
            return;
        }

        AudioManager.instance.PlayCaughtSound();
        progressText.text = "Caught! Press R to Restart";
        gameFinished = true;
    }

    public void EscapeMansion()
    {
        // The player can only escape after cleaning everything.
        if (DoorUnlocked)
        {
            AudioManager.instance.PlayWinSound();

            GameObject ghost = GameObject.Find("Ghost");

            if (ghost != null)
            {
                ghost.SetActive(false);
            }

            progressText.text = "Employee of the Month! You Win!";
            gameFinished = true;
        }
    }
}