using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // HUD references assigned in the Inspector.
    public TextMeshProUGUI progressText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI messageText;
    public GameObject missionPanel;

    // The player has 60 seconds to complete the room.
    public float timeRemaining = 60f;

    // Becomes true after all ectoplasm is cleaned.
    public bool DoorUnlocked { get; private set; }

    private int cleaned = 0;
    private int total = 4;
    private bool gameFinished = false;
    private bool warningPlayed = false;
    private bool gameStarted = false;

    void Awake()
    {
        instance = this;

        // Make sure the game is not paused after restarting.
        Time.timeScale = 1f;
    }

    void Start()
    {
        progressText.text = "Cleaned: 0 / 4";
        timerText.text = "Time: 60";

        // Show the dark panel and mission before the game starts.
        if (missionPanel != null)
        {
            missionPanel.SetActive(true);
        }

        messageText.text =
            "MISSION\n\n" +
            "Clean all four ectoplasm stains, avoid the investigators,\n" +
            "hide in the furniture when necessary, possess the lamp\n" +
            "to create a distraction, and reach the golden exit door\n" +
            "before time runs out.\n\n" +
            "CONTROLS\n\n" +
            "WASD / Arrow Keys - Move\n" +
            "E - Clean\n" +
            "Space - Hide\n" +
            "F - Possess Lamp\n" +
            "R - Restart\n\n" +
            "Press any key to begin";

        Time.timeScale = 0f;
    }

    void Update()
    {
        // Press R to restart the current room.
        if (Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // Wait for the player to read the mission.
        if (!gameStarted)
        {
            if (Input.anyKeyDown)
            {
                gameStarted = true;
                messageText.text = "";

                if (missionPanel != null)
                {
                    missionPanel.SetActive(false);
                }

                Time.timeScale = 1f;
            }

            return;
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

            ShowEndMessage(
                "TIME'S UP!\n\n" +
                "The mansion is still haunted.\n\n" +
                "Press R to restart."
            );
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

        ShowEndMessage(
            "CAUGHT!\n\n" +
            "The investigators found you.\n\n" +
            "Press R to restart."
        );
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

            ShowEndMessage(
                "EMPLOYEE OF THE MONTH!\n\n" +
                "You cleaned the mansion and escaped!"
            );
        }
    }

    private void ShowEndMessage(string message)
    {
        messageText.text = message;

        if (missionPanel != null)
        {
            missionPanel.SetActive(true);
        }

        gameFinished = true;
        Time.timeScale = 0f;
    }
}